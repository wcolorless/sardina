using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol
{
    public enum CommandType
    {
        None,
        Echo,
        EchoAnswer,
        FilePart,
        FilePartAnswer,
    }

    public static class CommandTypeExtensions
    {
        public static int GetCommandTypeCode(this CommandType type)
        {
            return (int)type;
        }
    }
}
