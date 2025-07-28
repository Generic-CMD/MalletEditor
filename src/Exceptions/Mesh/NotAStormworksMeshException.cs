using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Exceptions.Mesh
{
    public class NotAStormworksMeshException : Exception
    {
        public NotAStormworksMeshException() : base("The provided mesh is not a mesh. (Missing MESH file header.)") { }
    }
}
