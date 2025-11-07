using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol
{
    public class EchoCommand
    {
        public static byte[] GetCommand()
        {
            var type = CommandType.Echo;

            var result = new byte[]
            {
                0x77, 0x31, 0x32, 0x12, (byte)type.GetCommandTypeCode(), 0x12, 0x12
            };


            return result;
        }

        public static bool IsEchoCommand(byte[] data)
        {
            if (data.Length == 0)
                return false;

            if (data.Length < 7)
                return false;

            var type = CommandType.Echo;

            var headerOk = data[0] == 0x77 && data[1] == 0x31 && data[2] == 0x32 && data[3] == 0x12;
            var endOk = data[5] == 0x12 && data[6] == 0x12;

            var commad = data[4] == type.GetCommandTypeCode();

            

            return headerOk && endOk && commad;
        }
    }
}
