using Godot;
using Mallet.src.Enum;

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
