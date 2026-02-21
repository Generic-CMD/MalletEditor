using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.Tile;
using Mallet.src.Singletons;
using System;

namespace Mallet.src.Classes.Editor
{
	//Utility class for providing services that exist across the asset editor and the main editor.
	[GlobalClass]
	public partial class EditorServiceProvider : Node
	{
		//HACK: REFACTOR
		[Export] private Node3D Cursor;
		[Export] private StormworksScene EditorScene;
		public override void _Ready()
		{
			Cursor = Cursor ?? throw new MissingNodeReferenceException("Cursor");
			Cursor = EditorScene ?? throw new MissingNodeReferenceException("EditorScene");
		}
		public StormworksTile GetTileFromPosition(Vector2 position)
		{
			foreach (StormworksTile Tile in EditorScene.GetChildren())
			{
				var Tile2DPosition = new Vector2(Tile.GlobalPosition.X, Tile.GlobalPosition.Z);
				var XDifference = Math.Abs(position.X - Tile2DPosition.X);
				var YDifference = Math.Abs(position.Y - Tile2DPosition.Y);

				if (XDifference <= 500 && YDifference <= 500)
				{
					return Tile;
				}
			}
			return null;
		}
		public StormworksTileBase GetActiveTile()
		{
			if (ProjectState.CurrentArtificalScene is AssetEditorScene)
			{
				return (MalletAsset)ProjectState.CurrentArtificalScene.GetChild(0);
			}
			else
			{
				var pos2d = new Vector2(Cursor.Position.X,Cursor.Position.Z);
				return GetTileFromPosition(pos2d);
			}
		}
	}
}
