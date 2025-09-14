using System;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using Godot;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using Mallet.src.Singletons;
using Mallet.src.Static;

public partial class AddHandler : PopupMenu
{
    Node3D CameraTarget;
    Node3D TileHolder;
    FileDialog FileBrowser;
    Node3D SubjectTile;
    long SelectedOption;
    private enum AddType
    {
        Mesh,
        PhysicsMesh,
        OmniLight,
        SpotLight,
        TubeLight,
        EditArea,
        Interactable,
        LogicNode,
        TileMarker,
        Ladder,
        Perch,
        Fire,
        TrainTracks,
        Mineral
    }
    public override void _Ready()
    {
        IdPressed += OptionSelected;
        CameraTarget = GetNode<Node3D>("/root/Root/Environment/cameraMain/target");
        TileHolder = GetNode<Node3D>("/root/Root/Environment/StormworksScene");
    }

    private void OptionSelected(long id)
    {
        var Camera2DPosition = new Vector2(CameraTarget.GlobalPosition.X, CameraTarget.GlobalPosition.Z);
        SelectedOption = id;
        foreach (Node3D Tile in TileHolder.GetChildren())
        {
            var Tile2DPosition = new Vector2(Tile.GlobalPosition.X, Tile.GlobalPosition.Z);
            var XDifference = Math.Abs(Camera2DPosition.X - Tile2DPosition.X);
            var YDifference = Math.Abs(Camera2DPosition.Y - Tile2DPosition.Y);

            if (XDifference <= 500 && YDifference <= 500)
            {
                SubjectTile = Tile;
                break;
            }
        }

        if (SubjectTile is null)
        {
            GD.Print("No parent tile was found, cancelling operation");
            return;
        }

        switch (id)
        {
            case (int)AddType.Mesh:
                FileBrowser = CreateFileDialog("meshes/", "*.mesh");
                break;

            case (int)AddType.PhysicsMesh:
                FileBrowser = CreateFileDialog("meshes/", "*.phys");
                break;

            case (int)AddType.OmniLight:
                StormworksOmniLight NewLight = new();
                SubjectTile.AddChild(NewLight);
                NewLight.CreateLightRepresenation();
                NewLight.GlobalPosition = CameraTarget.GlobalPosition;
                break;

            case (int)AddType.SpotLight:
                StormworksSpotLight NewSpotLight = new();
                SubjectTile.AddChild(NewSpotLight);
                NewSpotLight.CreateLightRepresentation();
                NewSpotLight.GlobalPosition = CameraTarget.GlobalPosition;
                break;

            case (int)AddType.TubeLight:
                break;

            case (int)AddType.EditArea:
                break;

            case (int)AddType.Interactable:
                break;

            case (int)AddType.LogicNode:
                break;

            case (int)AddType.TileMarker:
                break;

            case (int)AddType.Ladder:
                break;

            case (int)AddType.Perch:
                break;

            case (int)AddType.Fire:
                break;

            case (int)AddType.TrainTracks:
                break;

            case (int)AddType.Mineral:
                break;
        }
    }

    private void CreatedDialogPathSelected(string path)
    {
        //TODO: If file exists outside of the project directory it needs to be copied (give notice to user)
        string projectPath = ProjectResourceResolver.FilePathExistsInMod(path);
        switch (SelectedOption)
        {
            case (int)AddType.Mesh:
                StormworksMesh NewMesh = new();
                SubjectTile.AddChild(NewMesh);
                NewMesh.LoadMesh(path);
                NewMesh.RomPath = Path.GetRelativePath($@"{EditorPreferences.StormworksAppDataDirectory}/data/mods/{EditorState.ActiveProjectName}/",path);
                NewMesh.SeasonalFlag = SeasonalFlagType.None;
                NewMesh.CreateCollider();
                NewMesh.GlobalPosition = CameraTarget.GlobalPosition;
                break;

            case (int)AddType.PhysicsMesh:
                break;
        }
        FileBrowser.QueueFree();


    }

        
    private FileDialog CreateFileDialog(string PathRelativeToProject, string FileType)
    {
        FileDialog CreatedFileDialog = new FileDialog();
        CreatedFileDialog.UseNativeDialog = true;
        CreatedFileDialog.Access = FileDialog.AccessEnum.Filesystem;
        CreatedFileDialog.FileMode = FileDialog.FileModeEnum.OpenFile;
        CreatedFileDialog.Title = "Select File to Add";
        CreatedFileDialog.OkButtonText = "Select File";
        CreatedFileDialog.AddFilter(FileType);

        CreatedFileDialog.CurrentDir = $"{EditorPreferences.StormworksAppDataDirectory }/data/mods/{EditorState.ActiveProjectName}/{PathRelativeToProject}";

        CreatedFileDialog.Visible = true;

        CreatedFileDialog.FileSelected += CreatedDialogPathSelected;
        return CreatedFileDialog;
    }


}
