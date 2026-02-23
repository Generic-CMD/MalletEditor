using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Exceptions.Tile
{
	public class TileSerializationException : Exception
	{
		public TileSerializationException(string message)
		 : base(message)
		{ }
	}
}
