using Godot;
using Mallet.src.Singletons;
using System;

public partial class Edit : PopupMenu
{
	private enum Options
	{ 
		Undo,
		Redo,
		History,
		Terrain,
		TileMode
	}
	public override void _Ready()
	{
		IdPressed += HandleRequest;
	}

	private void HandleRequest(long id)
	{
		var option = (Options)id;
		switch (option)
		{
			case Options.Terrain:
				EditorState.TerrainSelectable = !EditorState.TerrainSelectable;
				SetItemChecked((int)id, EditorState.TerrainSelectable);
				break;
			case Options.TileMode:
				EditorState.TilesSelectable = !EditorState.TilesSelectable;
				SetItemChecked((int)id, EditorState.TilesSelectable);
				EditorState.NotifySelectionModeChanged(EditorState.TilesSelectable);
				break;
		}
	}
}
