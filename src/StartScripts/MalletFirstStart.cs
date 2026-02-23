using System.Collections.Generic;
using System.IO;
using Godot;
using Mallet.src.Classes.Editor;
using MSenv = System.Environment;
public partial class MalletFirstStart : Control
{
	//TODO: Naming convention
	private string configDir = ProjectSettings.GlobalizePath("user://config.json");
	Panel titleScreen;
	LineEdit AppDataEdit;
	LineEdit SteamEdit;
	Button continueMallet;
	List<string> potentialSWpaths = new List<string>()
	{
		@"C:\Program Files (x86)\Steam\steamapps\common\Stormworks",
		@"D:\SteamLibrary\steamapps\common\Stormworks",
		@"E:\SteamLibrary\steamapps\common\Stormworks",
		@"F:\SteamLibrary\steamapps\common\Stormworks"
	};




	public override void _Ready()
	{
		titleScreen = GetNode<Panel>("Panel");
		AppDataEdit = titleScreen.GetNode<LineEdit>("adata_edit");
		SteamEdit = titleScreen.GetNode<LineEdit>("stdata_edit");
		continueMallet = titleScreen.GetNode<Button>("Button");

		continueMallet.Pressed += advanceButton;

		AppDataEdit.Text = @$"{MSenv.GetFolderPath(MSenv.SpecialFolder.ApplicationData)}\Stormworks";
		foreach (string s in potentialSWpaths)
		{
			if (Directory.Exists(s))
			{
				SteamEdit.Text = s;
			}
		}

	}
	private void advanceButton()
	{
		MalletConfigJSONManager.CreateEmptyJSON();
		MalletConfigJSONManager.SerializeJSON(AppDataEdit.Text, SteamEdit.Text);
		GetTree().ChangeSceneToFile("res://src/GodotScenes/start.tscn");
		Directory.CreateDirectory(ProjectSettings.GlobalizePath("user://mapbincache"));
	}
}
