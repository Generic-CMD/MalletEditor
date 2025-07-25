using Godot;
using System;
using static System.IO.Directory;
using static System.IO.DirectoryInfo;
public partial class Start : Control
{
    Panel root;
    Button projbutton;
    Button newbutton;
    LineEdit nameEdit;
    Button submitbutton;
    Label existsText;
    public FileDialog GlobalSelector;
    public string GlobalProjectPath;

    public string ProjectsDir = @"Projects\";
    public override void _Ready()
    {
        // ScreenSize = GetViewportRect().Size;
        root = (Panel)FindChild("Panel", true, true);
        projbutton = (Button)root.GetNode("projectselect");
        newbutton = (Button)root.GetNode("newproject");
        nameEdit = (LineEdit)root.GetNode("projectname");
        submitbutton = (Button)nameEdit.GetNode("namesubmit");
        existsText = (Label)nameEdit.GetNode("direxists");
        GlobalSelector = (FileDialog)root.GetNode("projectselector");
        projbutton.Pressed += ProjectPressed;
        newbutton.Pressed += NewProject;
        submitbutton.Pressed += SubmitName;
        GlobalSelector.DirSelected += ProjectSelected;
        GD.Print("Run");
    }

    private void ProjectSelected(string path)
    {
        GetTree().ChangeSceneToFile("selector.tscn");
    }

    public override void _Process(double delta)
    {
    }
    private void ProjectPressed()
    {
        GlobalSelector.Visible = true;
        GlobalSelector.SetCurrentDir(ProjectsDir);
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
