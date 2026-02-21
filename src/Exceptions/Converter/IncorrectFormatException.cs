using System;

namespace Mallet.src.Exceptions.Converter
{
    public class IncorrectFormatException : ConverterException
    {
        public IncorrectFormatException(string correctFormat) 
		 : base($"The provided file is not of the correct format. (Needs {correctFormat})") 
		{ }
    }
}
