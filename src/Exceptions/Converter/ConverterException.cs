using System;

namespace Mallet.src.Exceptions.Converter
{
	public abstract class ConverterException : Exception
	{
		public ConverterException(string message)
		 : base(message)
		{ }
	}

}
