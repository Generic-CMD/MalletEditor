using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Exceptions.Phys
{
    public class NotAStormworksPhysException : Exception
    {
        public NotAStormworksPhysException() : base("The provided mesh is not a mesh. (Missing MESH file header.)") { }
    }
}
