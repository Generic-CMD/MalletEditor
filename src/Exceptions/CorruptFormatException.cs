using System;

namespace Mallet.src.Exceptions
{
    public class CorruptFormatException : Exception
    {
        public CorruptFormatException(string format, string reason) : base($"The supplied \"${format}\" is corrupt and contains invalid attributes. ${reason}") { }
    }
}
