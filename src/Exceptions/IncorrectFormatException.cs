using System;

namespace Mallet.src.Exceptions
{
    public class IncorrectFormatException : Exception
    {
        public IncorrectFormatException(string requiredFormat) : base($"The supplied file is of an incorrect format. Requires: {requiredFormat}") { }
    }
}
