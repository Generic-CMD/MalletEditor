using Godot;
using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
	//youre on THIN ICE pal.
    [GlobalClass]
    internal partial class EditorStates : Node
    {
        public ToolType ActiveTool = ToolType.None;
        public bool Dragging = false;
        public bool EditingTerrain = false;
    }
}
