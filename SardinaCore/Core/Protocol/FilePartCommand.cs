using SardinaCore.Core.Protocol.FileWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol
{
    public class FilePartCommand
    {
        private static byte[] startName = { 0x13, 0x07, 0x13, 0x07, 0x0F };
        private static byte[] endName = { 0x17, 0x03, 0x17, 0x07, 0x01 };

        public static byte[] GetCommand(FilePartInfo part)
        {
            var type = CommandType.FilePart;

            var result = new List<byte>();

            result.Add(0x77);
            result.Add(0x31);
            result.Add(0x32);
            result.Add(0x12);
            result.Add((byte)type.GetCommandTypeCode());

            
            var hashData = Encoding.UTF8.GetBytes(part.Hash);
            result.AddRange(hashData);

            var size = BitConverter.GetBytes(part.TotalParts);
            result.AddRange(size);

            var currentPart = BitConverter.GetBytes(part.PartNumber);
            result.AddRange(currentPart);

            result.AddRange(startName);
            var fileName = Encoding.UTF8.GetBytes(part.Name);
            result.AddRange(fileName);
            result.AddRange(endName);

            result.AddRange(part.Data);
            

            result.Add(0x12);
            result.Add(0x12);


            return result.ToArray();
        }

        public static string GetHashFromPart(byte[] data)
        {
            var hashData = new byte[88];
            Array.Copy(data, 5, hashData, 0, 88);
            var hash = Encoding.UTF8.GetString(hashData);

            return hash;
        }

        public static int GetSize(byte[] data)
        {
            var sizeData = new byte[4];
            Array.Copy(data, 93, sizeData, 0, 4);
            var size = BitConverter.ToInt32(sizeData);

            return size;
        }

        public static int GetCurrentPart(byte[] data)
        {
            var currentPartData = new byte[4];
            Array.Copy(data, 97, currentPartData, 0, 4);
            var currentPart = BitConverter.ToInt32(currentPartData);

            return currentPart;
        }

        public static string GetFileName(byte[] data)
        {
            var startNameIndex = FindStartName(data);
            var endNameIndex = FindEndName(data);

            var size = endNameIndex - startNameIndex;

            var nameData = new byte[size];

            Array.Copy(data, startNameIndex, nameData, 0, size);

            var name = Encoding.UTF8.GetString(nameData);

            return name;
        }

        public static byte[] GetData(byte[] data)
        {
            var startDataIndex = FindEndName(data) + 5;
            var endDataIndex = data.Length - 2;

            var size = (endDataIndex - startDataIndex);

            var dataArray = new byte[size];

            Array.Copy(data, startDataIndex, dataArray, 0, size);

            return dataArray;
        }



        public static bool IsFilePartAnswerCommand(byte[] data)
        {
            if (data.Length == 0)
                return false;

            if (data.Length < 7)
                return false;

            var count = data.Length;

            var type = CommandType.FilePartAnswer;

            var headerOk = data[0] == 0x77 && data[1] == 0x31 && data[2] == 0x32 && data[3] == 0x12;
            var endOk = data[count - 1] == 0x12 && data[count - 2] == 0x12;

            var commad = data[4] == type.GetCommandTypeCode();

            return headerOk && endOk && commad;
        }

        public static bool IsFilePartCommand(byte[] data)
        {
            if (data.Length == 0)
                return false;

            if (data.Length < 7)
                return false;

            var count = data.Length;

            var type = CommandType.FilePart;

            var headerOk = data[0] == 0x77 && data[1] == 0x31 && data[2] == 0x32 && data[3] == 0x12;
            var endOk = data[count - 1] == 0x12 && data[count - 2] == 0x12;

            var commad = data[4] == type.GetCommandTypeCode();

            return headerOk && endOk && commad;
        }

        private static int FindStartName(byte[] data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == 0x13) 
                {
                     if(data[i] == 0x13 && 
                        data[i+1] == 0x07 && 
                        data[i+2] == 0x13 && 
                        data[i+3] == 0x07 && 
                        data[i+4] == 0x0F)
                    {
                        return i+5;
                    }
                }
            }

            return -1;
        }

        private static int FindEndName(byte[] data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == 0x17) 
                {
                    if (data[i] == 0x17 &&
                       data[i + 1] == 0x03 &&
                       data[i + 2] == 0x17 &&
                       data[i + 3] == 0x07 &&
                       data[i + 4] == 0x01)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }
    }
}
