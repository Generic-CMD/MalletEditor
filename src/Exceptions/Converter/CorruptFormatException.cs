using System;

namespace Mallet.src.Exceptions.Converter
{
    public class CorruptFormatException : ConverterException
    {
        public CorruptFormatException(string message) 
		 : base(message) 
		{ }
    }
}
