using System;
using System.IO;
using Godot;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.Tile;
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
			Transient = true;
			Access = FileDialog.AccessEnum.Filesystem;
			FileMode = FileDialog.FileModeEnum.OpenFile;
			Title = "Select File to Add";
			OkButtonText = "Select File";
			Filters = Filter;
			Visible = true;
		}
	}
	private partial class MoveDialog : FileDialog
	{
		public MoveDialog(string rootDirectory, string fileName)
		{
			Transient = true;
			UseNativeDialog = true;
			Access = FileDialog.AccessEnum.Filesystem;
			RootSubfolder = rootDirectory;
			FileMode = FileDialog.FileModeEnum.SaveFile;
			CurrentFile = fileName;
			Title = "Move File To Mod Rom Directory";
			OkButtonText = "Select New Directory";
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

	[Export]
	Node3D CameraTarget;
	[Export]
	StormworksScene StormworksScene;
	[Export] MalletEditorServiceProvider EditorServiceProvider;
	StormworksTileBase ParentNode;
	FileDialog FileBrowser;
	Node3D SubjectTile;
	AddType SelectedOption;
	public override void _Ready()
	{
		StormworksScene = StormworksScene ?? throw new MissingNodeReferenceException("StormworksScene");
		CameraTarget = CameraTarget ?? throw new MissingNodeReferenceException("CameraTarget");

		IdPressed += OptionSelected;
	}
	private void OptionSelected(long id)
	{
		var selectedType = (AddType)id;
		SelectedOption = selectedType;
		if (selectedType == AddType.Mesh || selectedType == AddType.PhysicsMesh)
		{
			FileBrowser = new AddDialog(["*.mesh"]);
			AddChild(FileBrowser);
			FileBrowser.Visible = true;
			FileBrowser.FileSelected += CreatedDialogPathSelected;
		}
		else
		{
			EditorServiceProvider.SpawnObjectInActiveTile(selectedType);
		}
	}

	private void CreatedDialogPathSelected(string firstFilepath)
	{
		GD.Print(firstFilepath);
		if (ProjectResourceResolver.FileIsRomResource(firstFilepath) == ProjectResourceResolver.RomLocation.None)
		{
			var fileName = firstFilepath.GetFile();
			var moveBrowser = new MoveDialog(Path.Combine(EditorPreferences.StormworksAppDataDirectory, "data", "mods", EditorState.ActiveProjectName), fileName);
			AddChild(moveBrowser);
			moveBrowser.Visible = true;
			moveBrowser.FileSelected += (string newFilepath) =>
			{
				GD.Print("lambda");
				GD.Print(newFilepath);
				File.Copy(firstFilepath, newFilepath);

				try { EditorServiceProvider.SpawnObjectInActiveTile(SelectedOption, newFilepath, firstFilepath); } 
				catch (Exception ex) { ExceptionDialog.Instance("Failed to add object!", ex);  }
					
			};
		}
		else
		{
			try { EditorServiceProvider.SpawnObjectInActiveTile(SelectedOption, romPath: firstFilepath);  }
			catch (Exception ex) { ExceptionDialog.Instance("Failed to add object!", ex); }
		}
		FileBrowser.QueueFree();
	}

}


