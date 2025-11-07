using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol.FileWork
{
    public class FileShredder
    {
        private const int maxPartSize = 1024 * 1024 * 4;
        
        public static async Task<List<FilePartInfo>> UnpackFileAsync(string pathToFile)
        {
            var result = new List<FilePartInfo>();

            var fileName = Path.GetFileName(pathToFile);
            

            if(System.IO.File.Exists(pathToFile))
            {
                var data = await System.IO.File.ReadAllBytesAsync(pathToFile);
                var dataParts = SplitByteArray(data);

                for(int i = 0; i < dataParts.Count; i++)
                {
                    var sha512 = SHA512.HashData(dataParts[i]);

                    var base64 = Convert.ToBase64String(sha512);

                    result.Add(new FilePartInfo()
                    {
                        Data = dataParts[i],
                        Name = fileName,
                        PartNumber = i,
                        TotalParts = dataParts.Count,
                        Hash = base64,
                    });
                }
            }

            return result;
        }

        private static List<byte[]> SplitByteArray(byte[] sourceArray)
        {
            if (sourceArray == null)
                throw new ArgumentNullException(nameof(sourceArray));

            if (sourceArray.Length == 0)
                return new List<byte[]>();

            const int chunkSize = maxPartSize;
            var result = new List<byte[]>();

            for (int i = 0; i < sourceArray.Length; i += chunkSize)
            {
                int currentChunkSize = Math.Min(chunkSize, sourceArray.Length - i);
                byte[] chunk = new byte[currentChunkSize];
                Array.Copy(sourceArray, i, chunk, 0, currentChunkSize);
                result.Add(chunk);
            }

            return result;
        }
    }
}
