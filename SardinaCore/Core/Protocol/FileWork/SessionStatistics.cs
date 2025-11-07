using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol.FileWork
{
    public class SessionStatistics
    {
        public static int FileSendCount { get; set; }
        public static int FileReceiveCount { get; set; }
        public static int SendBytes { get; set; }
        public static int ReceiveBytes { get; set;}
    }
}
