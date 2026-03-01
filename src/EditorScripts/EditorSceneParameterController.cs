using System.Collections.Generic;
using Godot;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using Mallet.src.Singletons;


public partial class EditorSceneParameterController : Node3D
{
	public override void _Ready()
	{
		GetTree().AutoAcceptQuit = false;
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
		MalletProjectJSONManager.SerializeJSON(currentTiles: EditorState.LoadedTiles,tilesHistory: TilesSelectedAtAnyPoint);
	}
	public override void _Notification(int what)
	{
		if (what == NotificationWMCloseRequest)
		{
			var window = new UserActionWindows.ConfirmationWindow("Are you sure you want to close the editor? Any unsaved progress will be lost!")
			{
				OkButtonText = "Close Editor"
			};
			AddChild(window);
			window.GetOkButton().Pressed += () => GetTree().Quit();
			window.GetCancelButton().Pressed += () => window.QueueFree();
		}
	}
}
