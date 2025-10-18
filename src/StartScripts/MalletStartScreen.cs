using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms.Design;
using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using static System.IO.Directory;
//TODO: Refactor to use static JSON class
public partial class MalletStartScreen : Control
{
    Panel root;
    Button projbutton;
    Button newbutton;
    LineEdit nameEdit;
    Button submitbutton;
    Label existsText;
    Button repoButton;
    Button prefButton;
    Panel prefPanel;
    string AppDataDirectory;
    public FileDialog GlobalSelector;
    public string GlobalProjectPath;

    private string ProjectsDir = ProjectSettings.GlobalizePath("user://projects//");
    private string configDir = ProjectSettings.GlobalizePath("user://config.json");
    public override void _Ready()
    {
        root = (Panel)FindChild("Panel", true, true);
        projbutton = root.GetNode<Button>("projectselect");
        newbutton = (Button)root.GetNode("newproject");
        nameEdit = (LineEdit)root.GetNode("projectname");
        submitbutton = (Button)nameEdit.GetNode("namesubmit");
        existsText = (Label)nameEdit.GetNode("direxists");
        GlobalSelector = (FileDialog)root.GetNode("projectselector");

        repoButton = (Button)root.GetNode("repository");
        prefButton = (Button)root.GetNode("preferences");

        projbutton.Pressed += ProjectPressed;
        newbutton.Pressed += NewProject;
        submitbutton.Pressed += SubmitName;
        GlobalSelector.DirSelected += ProjectSelected;

        prefPanel = (Panel)FindChild("Settings",true,true);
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
            EditorPreferences.StormworksAppDataDirectory  = AppDataDirectory;
        }

        repoButton.Pressed += openRepo;
        prefButton.Pressed += openPref;
        StartScreenTileLoader TileOrbitObject = GetNode<StartScreenTileLoader>("RNGTile");
        TileOrbitObject.SelectRandomTile();
    }

    private void openRepo()
    {
        OS.ShellOpen("https://github.com/Generic-CMD/MalletEditor");
    }

    private void openPref()
    {
        root.Visible = false;
        prefPanel.Visible = true;
    }
    private void ProjectSelected(string path)
    {
        string ProjectName = Path.GetFileNameWithoutExtension(path);
        GD.Print($"{path}/project.json");
        if (!File.Exists($"{path}/project.json"))
        {
            //TODO: Once error handling is complete, throw a message here about it not being a valid project file.
            return;
        }
        EditorState.ActiveProjectName = ProjectName;
        var JSON = MalletProjectJSONManager.DeserializeJSON();
        ProjectState.TilesSelectedLastSession = JSON.LastSelectedTiles;
        GetTree().ChangeSceneToFile("res://src/GodotScenes/selector.tscn");
    }

    private void ProjectPressed()
    {
        GlobalSelector.SetCurrentDir(ProjectsDir);
        GlobalSelector.Visible = true;
    }
    private void NewProject()
    {
        var projectData = nameEdit;
        projectData.Visible = true;

    }
    private void SubmitName()
    {
        var projectData = nameEdit;
        var ProjectName = projectData.Text;
        var ProjectDir = ProjectsDir + ProjectName;
        string SwModPath = $@"{AppDataDirectory}\data\mods\{ProjectName}";
        if (Exists(ProjectDir) || Exists(SwModPath))
        {
            existsText.Visible = true;
            return;
        }
        EditorState.ActiveProjectName = ProjectName;
        CreateDirectory($@"{ProjectDir}\assets");
        MalletProjectJSONManager.CreateEmptyJSON();
        CreateDirectory($@"{SwModPath}\data\tiles");
        CreateDirectory($@"{SwModPath}\meshes");

        var ModXML = IntermediateTileXMLConverter.CreateTemplateModXML(ProjectName);
        File.WriteAllText($@"{SwModPath}\mod.xml", ModXML);
        GetTree().ChangeSceneToFile("res://src/GodotScenes/selector.tscn");
        
    }
}
