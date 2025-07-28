using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Exceptions.Phys
{
    public class CorruptPhysException : Exception
    {
        public CorruptPhysException(string reasoning) : base($"The provided phys is corrupt. {reasoning}") { }
    }
}
