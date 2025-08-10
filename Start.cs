using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms.Design;
using Godot;
using static System.IO.Directory;

public partial class Start : Control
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

    private TileCacheGlobal tileCache;

    private string ProjectsDir = ProjectSettings.GlobalizePath("user://projects//");
    private string configDir = ProjectSettings.GlobalizePath("user://config.json");
    public override void _Ready()
    {
        // ScreenSize = GetViewportRect().Size;

        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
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
            GetTree().ChangeSceneToFile("firststart.tscn");
        }
        else
        {
            var rawJson = File.ReadAllText(configDir);
            var JSONread = JsonSerializer.Deserialize<ConfigJSON>(rawJson);
            AppDataDirectory = JSONread.swappdata;
            tileCache.SteamAppFilepath = JSONread.swsteamdata;
            tileCache.UserAppdataFilepath = AppDataDirectory;
        }

        repoButton.Pressed += openRepo;
        prefButton.Pressed += openPref;
        GD.Print("Run");
        RandomTileSelector TileOrbitObject = GetNode<RandomTileSelector>("RNGTile");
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
        GD.Print("Selected Project Path" + path);
        string dirName = Path.GetFileName(path);
        GD.Print($"Project Selected: {dirName}");

        tileCache.ActiveProjectName = dirName;

        GetTree().ChangeSceneToFile("selector.tscn");
    }

    private void ProjectPressed()
    {
        GD.Print("Project Press File Path" + ProjectsDir);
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
        GD.Print("Submit");
        var projectData = nameEdit;
        var ProjectName = projectData.Text;
        GD.Print(ProjectName);
        var ProjectDir = ProjectsDir + ProjectName;
        GD.Print(ProjectDir);

        if (Exists(ProjectDir))
        {
            existsText.Visible = true;
            return;
        }

        try
        {
            CreateDirectory(ProjectDir);
            var NewProjJson = File.Create(@$"{ProjectDir}\project.json");
            NewProjJson.Close();
            var newJsonTemplate = new ProjectJSONProperties()
            {
                LastSelectedTiles = [],
                TilesSelectedEver = [],
                FirstLaunch = false
            };

            File.WriteAllText(@$"{ProjectDir}\project.json",JsonSerializer.Serialize(newJsonTemplate));

            string SwModPath = $@"{AppDataDirectory}\data\mods\{ProjectName}";

            CreateDirectory(SwModPath);
            CreateDirectory($@"{SwModPath}\data");
            CreateDirectory($@"{SwModPath}\data\tiles");
            CreateDirectory($@"{SwModPath}\meshes");
            FileStream ModXMLConfig = File.Create(@$"{SwModPath}\mod.xml");

            string xmlFormat = $"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n<mod name=\"{ProjectName}\" author=\"None\" desc=\"Created by Mallet Editor\" />";

            ModXMLConfig.Write(Encoding.ASCII.GetBytes(xmlFormat));
            
            string dirName =  ProjectName;
            GD.Print("Directory Name B" + dirName);
            tileCache.ActiveProjectName = dirName;

            GetTree().ChangeSceneToFile("selector.tscn");
            
            GD.Print("Success");
        }
        catch (UnauthorizedAccessException e)
        {
            GD.PrintErr(e);
            return;
        }


    }
}
