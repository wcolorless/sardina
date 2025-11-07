using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol
{
    public class EchoAnswerCommand
    {
        public static byte[] GetAnswerCommand()
        {
            var hostName = AppGlobal.Settings.MyHostName;
            var data = Encoding.UTF8.GetBytes(hostName);

            var result = new List<byte>();
            result.Add(0x77);
            result.Add(0x31);
            result.Add(0x32);
            result.Add(0x12);
            result.AddRange(data);

            return result.ToArray();
        }

        public static string GetHostName(byte[] data)
        {
            if(data.Length <= 4)
                return string.Empty;

            var nameData = data.Skip(4).ToArray();

            var name = Encoding.UTF8.GetString(nameData);

            return name;
        }
    }
}
