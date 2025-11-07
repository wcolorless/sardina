using SardinaCore.Core.Protocol.FileWork;
using SardinaCore.Core.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol
{
    public class CommandAnalyzer
    {
        public static async Task<byte[]> ProcessAndGetAnswerAsync(byte[] data)
        {
            var result = new List<byte>();

            var commandType = CommandDetector.Detect(data);

            switch (commandType)
            {
                case CommandType.None: 
                    result.Add(0x00);
                    break;

                case CommandType.Echo:
                    var echoAnswerData  = EchoAnswerCommand.GetAnswerCommand();
                    result.AddRange(echoAnswerData);
                    break;

                case CommandType.FilePart:
                    var isOkPart = await FileGluer.Glu(data);
                    var partAnswer = FilePartAnswerCommand.GetCommand(isOkPart);
                    result.AddRange(partAnswer);
                    break;
            }

            return result.ToArray();
        }
    }
}
