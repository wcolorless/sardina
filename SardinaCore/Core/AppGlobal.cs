using SardinaCore.Core.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core
{
    public class AppGlobal
    {
        public static AppSettings Settings { get; set; }
        public static int CurrentPart { get; set; }
        public static int TotalPart { get; set; }

        public static Action ShowReceiveDataDelegate { get; set; }
        public static Action HideSendDataDelegate { get; set; }
    }
}
