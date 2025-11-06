using System;
using System.IO;
using System.Linq;
using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using Mallet.src.Singletons;
using Mallet.src.Static;
using Mallet.src.Abstract;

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
	private partial class InformMove : AcceptDialog
	{
		public InformMove()
		{
			DialogText = "Selected file was moved to mod directory!";
			Size = new Vector2I(520, 100);
			InitialPosition = WindowInitialPosition.CenterMainWindowScreen;
			Visible = true;
		}

	}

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
	[Export]
	Node3D CameraTarget;
	[Export]
    StormworksScene StormworksScene;
    StormworksLoadable ParentNode;
    FileDialog FileBrowser;
    Node3D SubjectTile;
    long SelectedOption;
    public override void _Ready()
    {
		StormworksScene = StormworksScene ?? throw new MissingNodeReferenceException("StormworksScene");
		CameraTarget = CameraTarget ?? throw new MissingNodeReferenceException("CameraTarget");

        IdPressed += OptionSelected;
    }
    private void OptionSelected(long id)
    {
        var Camera2DPosition = new Vector2(CameraTarget.GlobalPosition.X, CameraTarget.GlobalPosition.Z);
        SelectedOption = id;
        if (ProjectState.CurrentArtificalScene is EditorRoot)
        {
            foreach (StormworksTile Tile in StormworksScene.GetChildren())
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
			ParentNode = AssetEditorState.CurrentAsset;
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
		string checkInMod = ProjectResourceResolver.FilePathExistsInMod(path); //HACK: All of this isnt great.. (only allows this to go in meshes base folder)
		string file = path.GetFile();
		var FilePathInMod = $"{EditorPreferences.StormworksAppDataDirectory}/data/mods/{EditorState.ActiveProjectName}/meshes/{file}";
		var pathToRom = $"{EditorPreferences.StormworksSteamDirectory}/rom";
		var StormworksVanillaMeshesDirectory = $"{pathToRom}/meshes/";
		string correctRomPath = $"meshes/{file}";
		if (checkInMod == path && !Directory.GetFiles(StormworksVanillaMeshesDirectory, "*.*",SearchOption.AllDirectories).Contains(file))
        {
            File.Copy(path, FilePathInMod);
			var moveDialog = new InformMove();
			AddChild(moveDialog);
        }
		switch (SelectedOption)
        {

            case (int)AddType.Mesh:
				var newMesh = ParentNode.InstansiateObject<StormworksMesh>();
                newMesh.LoadMesh(path);
				newMesh.RomPath = correctRomPath; //HACK:: Not actually the rom path
                newMesh.BuildCollider();
				newMesh.GlobalPosition = CameraTarget.GlobalPosition;
                break;
            case (int)AddType.PhysicsMesh:
				var newPhys = ParentNode.InstansiateObject<StormworksPhys>();
				newPhys.LoadFromFile(path);
				newPhys.RomPath = correctRomPath;
				newPhys.BuildCollider();
                newPhys.GlobalPosition = CameraTarget.GlobalPosition;
                break;
        }
        FileBrowser.QueueFree();
    }

}


