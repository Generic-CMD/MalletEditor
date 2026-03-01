using Godot;
using Mallet.src.Classes.Editor;

public partial class Directories : Button
{
	[Export] private LineEdit AppData;
	[Export] private LineEdit SteamApp;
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
		SettingsSaveHandler.RequestSaveSettings += OnSave;
;
	}
	public override void _ExitTree()
	{
		SettingsSaveHandler.RequestSaveSettings -= OnSave;
	}

	private void OnSave()
	{
		MalletConfigJSONManager.SerializeJSON(AppData.Text, SteamApp.Text);
	}
}
