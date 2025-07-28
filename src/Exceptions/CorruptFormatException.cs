using System;

namespace Mallet.src.Exceptions
{
    public class CorruptFormatException : Exception
    {
        public CorruptFormatException(string reason) : base($"The supplied file is corrupt and contains invalid attributes. ${reason}") { }
    }
}
