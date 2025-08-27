using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
    [GlobalClass]
    internal partial class InternalClipboard : Node
    {
        //TODO: Simplify list creation across project as shown.
        public List<Node> CopiedObjects { get; private set; } = [];

        public void AddObject(Node nodeToAdd)
        {
            CopiedObjects.Add(nodeToAdd);
        }
    }
}
