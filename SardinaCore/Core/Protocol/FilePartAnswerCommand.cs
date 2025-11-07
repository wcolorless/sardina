using SardinaCore.Core.Protocol.FileWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol
{
    public class FilePartAnswerCommand
    {
        public static byte[] GetCommand(ErrorCode code)
        {
            var type = CommandType.FilePartAnswer;

            var result = new List<byte>();

            result.Add(0x77);
            result.Add(0x31);
            result.Add(0x32);
            result.Add(0x12);
            result.Add((byte)type.GetCommandTypeCode());

            var answer = (byte)code;
            result.Add(answer);

            result.Add(0x12);
            result.Add(0x12);



            return result.ToArray();
        }

        public static bool IsOkAnswer(byte[] data)
        {
            var isCommand = FilePartCommand.IsFilePartAnswerCommand(data);
            var isOk = data[5] == 0x00;

            return isCommand && isOk;
        }

       
    }
}
