using SardinaCore.Core.Hosts;
using SardinaCore.Core.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Sardina.Core
{
    public class UIAppGlobal
    {
        public static TcpServer TcpServer { get; set; }

        public static HostInfo SelectedHost {get;set;}
        public static TextBlock StatusBlock { get; set;}

    }
}
