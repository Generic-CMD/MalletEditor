using Godot;
using Mallet.src.Classes.Tile;
using System;

namespace Mallet.src.Classes.Editor
{
	//Utility class for providing services that exist across the asset editor and the main editor.
	[GlobalClass]
	public partial class EditorServiceProvider : Node
	{
		public StormworksTileBase GetActiveTile()
		{
			throw new NotImplementedException();
		}
	}
}
