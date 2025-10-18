using System;
using System.IO;
using System.Linq;
using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using Mallet.src.Singletons;
using Mallet.src.Static;


public partial class AddObjectMenu : PopupMenu
{
    private partial class AddDialog : FileDialog
    {
        public AddDialog(string[] Filter)
        {
            UseNativeDialog = true;
            Access = FileDialog.AccessEnum.Filesystem;
            FileMode = FileDialog.FileModeEnum.OpenFile;
            Title = "Select File to Add";
            OkButtonText = "Select File";
            Filters = Filter;
            Visible = true;
        }
    }
    Node3D CameraTarget;
    Node3D TileHolder;
    Node3D ParentNode;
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
        CameraTarget = GetNode<Node3D>("/root/Root/EditorCamera/TargetPointer");
        TileHolder = GetNode<Node3D>("/root/Root/EditorRoot/StormworksScene");
    }
    private void OptionSelected(long id)
    {
        var Camera2DPosition = new Vector2(CameraTarget.GlobalPosition.X, CameraTarget.GlobalPosition.Z);
        SelectedOption = id;
        if (ProjectState.CurrentArtificalScene is EditorRoot)
        {
            foreach (Node3D Tile in TileHolder.GetChildren())
            {
                var Tile2DPosition = new Vector2(Tile.GlobalPosition.X, Tile.GlobalPosition.Z);
                var XDifference = Math.Abs(Camera2DPosition.X - Tile2DPosition.X);
                var YDifference = Math.Abs(Camera2DPosition.Y - Tile2DPosition.Y);

                if (XDifference <= 500 && YDifference <= 500)
                {
                    ParentNode = Tile;
                    break;
                }
            }
        }
        else if (ProjectState.CurrentArtificalScene is AssetEditorRoot)
        {
            ParentNode = GetNode<Node3D>("/root/Root/AssetEditorRoot/MalletAssetScene");
        }
        if (ParentNode is null)
        {
            GD.Print("No parent tile was found, cancelling operation");
            return;
        }

        switch (id)
        {
            case (int)AddType.Mesh:
                FileBrowser = new AddDialog(["*.mesh"]);
                FileBrowser.FileSelected += CreatedDialogPathSelected;
                break;

            case (int)AddType.PhysicsMesh:
                FileBrowser = new AddDialog(["*.phys"]);
                FileBrowser.FileSelected += CreatedDialogPathSelected;
                break;

            case (int)AddType.OmniLight:
                StormworksOmniLight NewLight = new();
                ParentNode.AddChild(NewLight);
                NewLight.CreateLightRepresenation();
                NewLight.GlobalPosition = CameraTarget.GlobalPosition;
                break;

            case (int)AddType.SpotLight:
                StormworksSpotLight NewSpotLight = new();
                ParentNode.AddChild(NewSpotLight);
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
        string CheckInMod = ProjectResourceResolver.FilePathExistsInMod(path);
        var FilePathInMod = $"{EditorPreferences.StormworksAppDataDirectory}/data/mods/{EditorState.ActiveProjectName}/meshes/{path.GetFile()}";
        var StormworksVanillaMeshesDirectory = $"{EditorPreferences.StormworksSteamDirectory}/rom/meshes/";
        if (CheckInMod == path && Directory.GetFiles(StormworksVanillaMeshesDirectory, "*.*",SearchOption.AllDirectories).Contains(path.GetFile()))
        {
            File.Copy(path, FilePathInMod);
        }

        switch (SelectedOption)
        {
            case (int)AddType.Mesh:
                StormworksMesh NewMesh = new()
                {
                    RomPath = Path.GetRelativePath($@"{EditorPreferences.StormworksAppDataDirectory}/data/mods/{EditorState.ActiveProjectName}/", path),
                    SeasonalFlag = SeasonalFlagType.None
                };
                NewMesh.LoadMesh(path);
                NewMesh.BuildCollider();
                ParentNode.AddChild(NewMesh);
                NewMesh.AddToGroup(ParentNode.Name);
                GD.Print(ParentNode.Name);
                NewMesh.GlobalPosition = CameraTarget.GlobalPosition;
                break;

            case (int)AddType.PhysicsMesh:
                StormworksPhys NewPhys = new()
                {
                    SeasonalFlag = SeasonalFlagType.None,
                    GlobalPosition = CameraTarget.GlobalPosition,
                };
                NewPhys.LoadFromFile(path);
                NewPhys.BuildCollider();
                ParentNode.AddChild(NewPhys);
                NewPhys.AddToGroup(SubjectTile.Name);
                NewPhys.GlobalPosition = CameraTarget.GlobalPosition;
                break;
        }
        FileBrowser.QueueFree();

    }

}


