using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Godot;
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
		CurrentDir = ProjectSettings.GlobalizePath($@"{EditorPreferences.StormworksAppDataDirectory}\data\mods\");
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

	private void RequestImportProject()
	{
		var dialog = new ImportProjectDialog();
		AddChild(dialog);
		dialog.DirSelected += ImportProject;
	}

	private void ImportProject(string dir)
	{
		var modName = Path.GetFileNameWithoutExtension(dir);
		if (Exists(ProjectsDir.PathJoin(modName)))
		{
			var warning = new UserActionWindows.AcceptWindow("There is already a project with this name! Please rename the mod you are attempting to import.");
			AddChild(warning);
			return;
		}
		CreateNewProject(modName, true);

	}

	private void RequestCreateNewProject()
	{
		var window = GD.Load<PackedScene>("res://src/GodotScenes/FieldWindow.tscn").Instantiate() as FieldWindow; //TODO: Include this in useractionwindow]
		AddChild(window);
		window.Title = "Mallet Editor";
		window.Label.Text = "Please provide a unique name for the new project!";

		window.UserInputSubmitted += (string input) => CreateNewProject(input, false);
	}

	private void CreateNewProject(string UserInput, bool omitMod)
	{
		var projectName = UserInput;
		var invalidChars = Path.GetInvalidFileNameChars();
		if (projectName.Any(c => invalidChars.Contains(c)))
		{
			var warningWindow = new UserActionWindows.AcceptWindow("The provided project name contains an invalid character!");
			AddChild(warningWindow);
			return;
		}
		var projectDirectory = ProjectsDir.PathJoin(projectName);
		var modDirectory = ProjectSettings.GlobalizePath($@"{AppDataDirectory}\data\mods\{projectName}");

		if (Exists(projectDirectory) || (Exists(modDirectory) & !omitMod))
		{
			var warningWindow = new UserActionWindows.AcceptWindow("There is already a project with this name!");
			AddChild(warningWindow);
			return;
		}

		//generate mallet project directory structure
		EditorState.ActiveProjectName = projectName;
		CreateDirectory($@"{projectDirectory}/assets");
		MalletProjectJSONManager.CreateEmptyJSON(projectName);

		//generate stormworks mod directory structure
		if (!omitMod)
		{
			CreateDirectory($@"{modDirectory}\data\tiles");
			CreateDirectory($@"{modDirectory}\meshes");
			var ModXML = IntermediateTileXMLConverter.CreateTemplateModXML(projectName);
			File.WriteAllText($@"{modDirectory}\mod.xml", ModXML);
		}

		GetTree().ChangeSceneToFile("res://src/GodotScenes/selector.tscn");
	}

	private void ProjectSelected()
	{
		if (ProjectPopulator.SelectedProject == null)
		{
			var window = new UserActionWindows.AcceptWindow("You have not selected a project to load! To select a project, you need to click on it in the list!");
			AddChild(window);
			return;
		}
		var projectName = ProjectPopulator.SelectedProject.Name;
		if (projectName == null || projectName == string.Empty)
		{
			ExceptionDialouge.Instance("Cannot resolve project name!", new ArgumentNullException());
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


