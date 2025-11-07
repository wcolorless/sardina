using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol
{
    public class CommandDetector
    {
        public static CommandType Detect(byte[] data)
        {
            if(EchoCommand.IsEchoCommand(data))
                return CommandType.Echo;

            if(FilePartCommand.IsFilePartCommand(data))
                return CommandType.FilePart;

            return CommandType.None;
        }
    }
}
