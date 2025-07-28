using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Exceptions.Mesh
{
    public class CorruptMeshException : Exception
    {
        public CorruptMeshException(string reasoning) : base($"The provided mesh is corrupt. {reasoning}") { }
    }
}
