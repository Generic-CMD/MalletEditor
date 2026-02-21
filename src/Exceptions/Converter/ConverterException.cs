using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Exceptions.Converter
{
	public abstract class ConverterException : Exception
	{
		public ConverterException(string message)
		 : base(message)
		{}
	}
	
}
