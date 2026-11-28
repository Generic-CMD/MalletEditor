using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Godot;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using static System.IO.Directory;


internal partial class ImportProjectDialog : FileDialog
{
	internal ImportProjectDialog()
	{
		UseNativeDialog = true;
		Access = FileDialog.AccessEnum.Filesystem;
		FileMode = FileDialog.FileModeEnum.OpenDir;
		Title = "Select Mod to Import";
		OkButtonText = "Select Mod Directory";
		CurrentDir = ProjectSettings.GlobalizePath($@"{EditorPreferences.StormworksAppDataDirectory}/data/mods/");
		Visible = true;
	}
}
public partial class MalletStartScreen : Control
{
	Panel root;
	[Export] Button SelectProjectButton;
	[Export] Button NewProjectButton;
	[Export] Button OpenRepositoryButton;
	[Export] Button OpenPreferencesButton;
	[Export] Button ImportProjectButton;
	[Export] ProjectPopulator ProjectPopulator;
	[Export] Button SettingButton;
	private string AppDataDirectory;
	public string GlobalProjectPath;

	private string ProjectsDir = ProjectSettings.GlobalizePath("user://projects//");
	private string configDir = ProjectSettings.GlobalizePath("user://config.json");
	public override void _Ready()
	{
		GetTree().AutoAcceptQuit = true;

		root = (Panel)FindChild("Panel", true, true);

		SelectProjectButton.Pressed += ProjectSelected;
		NewProjectButton.Pressed += RequestCreateNewProject;
		OpenRepositoryButton.Pressed += OpenRepository;
		OpenPreferencesButton.Pressed += OpenPreferences;//TOdo: same exact thing is called in editor settings, static is in play for later
		ImportProjectButton.Pressed += RequestImportProject;

		if (!Exists(ProjectsDir))
		{
			CreateDirectory(ProjectsDir);
		}
		if (!File.Exists(configDir))
		{
			GetTree().ChangeSceneToFile("res://src/GodotScenes/firststart.tscn");
		}
		else
		{
			var rawJson = File.ReadAllText(configDir);
			var JSONread = JsonSerializer.Deserialize<ConfigJSON>(rawJson);
			AppDataDirectory = JSONread.SWAppDataDirectory;
			EditorPreferences.StormworksSteamDirectory = JSONread.SWSteamDirectory;
			EditorPreferences.StormworksAppDataDirectory = AppDataDirectory;
		}

		StartScreenTileLoader TileOrbitObject = GetNode<StartScreenTileLoader>("RNGTile");
		TileOrbitObject.SelectRandomTile();
	}

	public override void _ExitTree()
	{
		SelectProjectButton.Pressed -= ProjectSelected;
		NewProjectButton.Pressed -= RequestCreateNewProject;
		OpenRepositoryButton.Pressed -= OpenRepository;
		OpenPreferencesButton.Pressed -= OpenPreferences;//TOdo: same exact thing is called in editor settings, static is in play for later
		ImportProjectButton.Pressed -= RequestImportProject;
	}

	private void RequestImportProject()
	{
		var dialog = new ImportProjectDialog();
		AddChild(dialog);
		dialog.DirSelected += ImportProject;
	}
	
	private void ImportProject(string dir)
	{
		var modName = Path.GetFileName(dir);
		if (Exists(ProjectsDir.PathJoin(modName)))
		{
			NotificationDialog.Instance("There is already a project with this name! Please rename the mod you are attempting to import.");
			return;
		}
		CreateNewProject(modName, true);

	}

	private void RequestCreateNewProject()
	{
		var window = UserFieldDialog.Instance("Please provide a unique name for the new project!", (string input) => CreateNewProject(input, false));
	}

	private void CreateNewProject(string UserInput, bool omitMod)
	{
		var projectName = UserInput;
		var invalidChars = Path.GetInvalidFileNameChars();
		if (projectName.Any(c => invalidChars.Contains(c)))
		{
			NotificationDialog.Instance("The provided project name contains an invalid character!");
			return;
		}
		var projectDirectory = ProjectsDir.PathJoin(projectName);
		var modDirectory = ProjectSettings.GlobalizePath($@"{AppDataDirectory}/data/mods/{projectName}");

		if (Exists(projectDirectory) || (Exists(modDirectory) & !omitMod))
		{
			NotificationDialog.Instance("There is already a project with this name!");
			return;
		}

		//generate mallet project directory structure
		EditorState.ActiveProjectName = projectName;
		CreateDirectory($@"{projectDirectory}/assets");
		MalletProjectJSONManager.CreateEmptyJSON(projectName);

		//generate stormworks mod directory structure
		if (!omitMod)
		{
			CreateDirectory($@"{modDirectory}/data/tiles");
			CreateDirectory($@"{modDirectory}/meshes");
			var ModXML = IntermediateTileXMLConverter.CreateTemplateModXML(projectName);
			File.WriteAllText($@"{modDirectory}/mod.xml", ModXML);
		}

		GetTree().ChangeSceneToFile("res://src/GodotScenes/selector.tscn");
	}

	private void ProjectSelected()
	{
		if (ProjectPopulator.SelectedProject == null)
		{
			NotificationDialog.Instance("You have not selected a project to load! To select a project, you need to click on it in the list!");
			return;
		}
		var projectName = ProjectPopulator.SelectedProject.Name;
		if (projectName == null || projectName == string.Empty)
		{
			ExceptionDialog.Instance("Cannot resolve project name!", new ArgumentNullException());
		}

		EditorState.ActiveProjectName = projectName;

		var JSON = MalletProjectJSONManager.DeserializeJSON();

		ProjectState.TilesSelectedLastSession = JSON.LastSelectedTiles;

		GetTree().ChangeSceneToFile("res://src/GodotScenes/selector.tscn");

	}

	private void OpenRepository()
	{
		OS.ShellOpen("https://github.com/Generic-CMD/MalletEditor");
	}

	private void OpenPreferences()
	{
		var window = GD.Load<PackedScene>("res://src/GodotScenes/SettingsWindow.tscn").Instantiate();
		AddChild(window);
	}
}


