using Godot;
using Mallet.src.Classes.Editor;
using System;

public partial class Directories : PanelContainer
{
	[Export] private LineEdit AppData;
	[Export] private LineEdit SteamApp;
	[Export] private Button Save;
 	public override void _Ready()
	{
		var json = MalletConfigJSONManager.DeserializeJSON();
		AppData.Text = json.SWAppDataDirectory;
		SteamApp.Text = json.SWSteamDirectory;
		if (GetTree().CurrentScene.Name != "start") //TODO: possibly a better way to find scene?
		{
			AppData.Editable = false;
			SteamApp.Editable = false;
		}
		Save.Pressed += () => MalletConfigJSONManager.SerializeJSON(AppData.Text, SteamApp.Text)
;	}
}
