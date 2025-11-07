using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol.FileWork
{
    public class FilePartInfo
    {
        public string Name { get; set; }
        public string Hash { get; set; }
        public int PartNumber { get; set; }
        public int TotalParts { get; set; }
        public byte[] Data { get; set; }
    }
}
