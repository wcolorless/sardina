using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol.FileWork
{
    public class AssemblingFile
    {
        public string FileName { get; set; }
        public int TotalParts { get; set; }
        public int AlreadyDataParts { get; set; }
        public List<byte> Data {  get; set; } = new List<byte> { };

        public AssemblingFile(int totalParts, string name)
        {
            TotalParts = totalParts;
            FileName = name;
            AlreadyDataParts = 0;
        }

        public void AddData(byte[] data)
        {
            Data.AddRange(data);
            AlreadyDataParts++;
        }


        public async Task BakeFile()
        {
            var path = "C:\\Sardina";

            var filePath = Path.Combine(path, FileName);

            if(File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            await File.WriteAllBytesAsync(filePath, Data.ToArray());
        }
    }
}
