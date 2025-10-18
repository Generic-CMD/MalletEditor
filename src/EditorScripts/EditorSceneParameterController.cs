using System;
using System.Collections.Generic;
using System.IO;
using System.Security.AccessControl;
using System.Text.Json;
using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Singletons;


public partial class EditorSceneParameterController : Node3D
{
	
	
	public override void _Ready()
	{

		ProjectJSON DeserializedProjectJSON = MalletProjectJSONManager.DeserializeJSON();

		List<string> TilesSelectedAtAnyPoint = DeserializedProjectJSON.TilesSelectedEver;
		GD.Print($"Tiles selected any time {TilesSelectedAtAnyPoint}");
		GD.Print($"LoadedTiles {EditorState.LoadedTiles}");
		foreach (string s in EditorState.LoadedTiles)
		{
			GD.Print(s);
			if (!TilesSelectedAtAnyPoint.Contains(s))
			{
				TilesSelectedAtAnyPoint.Add(s);
			}
		}
		GD.Print(EditorState.LoadedTiles);
		MalletProjectJSONManager.SerializeJSON(EditorState.LoadedTiles, TilesSelectedAtAnyPoint, null, null);
	}
}
