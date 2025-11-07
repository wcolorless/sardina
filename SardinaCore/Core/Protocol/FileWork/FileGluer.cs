using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol.FileWork
{
    public class FileGluer
    {
        private static Dictionary<string, AssemblingFile> Files = new Dictionary<string, AssemblingFile>();
        
        public static async Task<ErrorCode> Glu(byte[] data)
        {
            if(FilePartCommand.IsFilePartCommand(data))
            {
                var hash = FilePartCommand.GetHashFromPart(data);
                var size = FilePartCommand.GetSize(data);
                var currentPart = FilePartCommand.GetCurrentPart(data);
                var fileName = FilePartCommand.GetFileName(data);

                if(currentPart == 0)
                {
                    AppGlobal.TotalPart = size;
                    AppGlobal.ShowReceiveDataDelegate();
                }

                AppGlobal.CurrentPart = currentPart;


                var dataArray = FilePartCommand.GetData(data);
                SessionStatistics.ReceiveBytes += dataArray.Length;
                AssemblingFile asmFile = null;

                var receivedHash = Convert.ToBase64String(SHA512.HashData(dataArray));
                var hashCompareOk = string.Equals(hash, receivedHash);

                if (!hashCompareOk)
                {
                    return ErrorCode.HashError;
                }

                if (Files.ContainsKey(fileName))
                {
                    asmFile = Files[fileName];
                }
                else
                {
                    asmFile = new AssemblingFile(size, fileName);
                    Files[fileName] = asmFile;
                }

                asmFile.AddData(dataArray);

                var canBakeFile = currentPart == (size - 1);

                if(canBakeFile)
                {
                   SessionStatistics.FileReceiveCount++;
                   await asmFile.BakeFile();
                   Files.Remove(fileName);
                }

                return ErrorCode.Success;
            }

            return ErrorCode.CommandError;
        }
    }
}
