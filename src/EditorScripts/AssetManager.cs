using System;
using System.IO;
using System.Xml.Linq;
using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using Mallet.src.Classes.Dialogs;


internal partial class AssetDialog : FileDialog
{
	internal AssetDialog()
	{
		UseNativeDialog = true;
		Access = FileDialog.AccessEnum.Filesystem;
		FileMode = FileDialog.FileModeEnum.OpenFile;
		Title = "Select File to Add";
		OkButtonText = "Select File";
		Filters = ["*.malletasset"];
		CurrentDir = ProjectSettings.GlobalizePath($"user://projects/{EditorState.ActiveProjectName}/assets/");
		Visible = true;
	}
}

public partial class AssetManager : VBoxContainer
{
	private PackedScene AssetObject;
	[Export] private VBoxContainer AssetContainer;
	[Export] private Button AddAsset;
	[Export] private Button ImportAsset;
	private string ProjectAssetDirectory;
	public override void _Ready()
	{
		AssetObject = GD.Load<PackedScene>("res://src/GodotScenes/AssetObject.tscn");
		ProjectAssetDirectory = ProjectSettings.GlobalizePath($"user://projects//{EditorState.ActiveProjectName}//assets");
		AddAsset.Disabled = true;

		AddAsset.Pressed += RequestCreateAsset;
		ImportAsset.Pressed += ImportAssetButtonPressed;
		ProjectState.ArtificalSceneChanged += SceneChanged;
		PopulateAssetManager();
		//TODO: check if exists and throw error if not..
	}

	public override void _ExitTree()
	{
		AddAsset.Pressed -= RequestCreateAsset;
		ImportAsset.Pressed -= ImportAssetButtonPressed;
		ProjectState.ArtificalSceneChanged -= SceneChanged;
	}

	private void SceneChanged(Node3D Scene)
	{
		if (Scene is AssetEditorRoot)
		{
			AddAsset.Disabled = false;
		}
		else if (Scene is EditorRoot)
		{
			AddAsset.Disabled = true;
		}
	}

	private void ImportAssetButtonPressed()
	{

	}

	#region Handling for adding new assets
	private void RequestCreateAsset()
	{
		UserFieldDialog.Instance("Please provide a unique name for the new asset!", (string input) => CreateNewAssetContainer(input));
	}
	private void CreateNewAssetContainer(string UserInput)
	{
		var NewName = UserInput;
		if (File.Exists($"{AssetEditorState.AssetStorageDirectory}/{NewName}.malletasset"))
		{
			NotificationDialog.Instance("Asset already exists!");
			return;
		}
		var NewXDoc = CreateNewAssetXML("MALLETASSET", NewName);
		CreateNewAssetObject(NewXDoc, false);
	}

	private void AssetSelected(string path)
	{
		GD.Print($"Asset selected at path {path}"); //TODO: check if mallet asset
		var NewXDoc = CreateNewAssetXML(path.GetExtension().ToUpper(), Path.GetFileNameWithoutExtension(path));
		CreateNewAssetObject(NewXDoc, false);
	}
	#endregion
	public void PopulateAssetManager()
	{
		string[] AssetFiles;
		try
		{ 
			AssetFiles = Directory.GetFiles(ProjectAssetDirectory);
			//TODO: maybe thread this, depending on how long it takes
			foreach (var AssetFile in AssetFiles)
			{
				try
				{
					//TODO: Upgrade this to check if it is an asset JSON, not just a json file
					if (AssetFile.GetExtension().ToLower() != "malletasset") continue;
					var AssetName = Path.GetFileNameWithoutExtension(AssetFile);
					var AssetXDocument = IntermediateTileXMLConverter.FromStormworksRepresentation(AssetFile);
					CreateNewAssetObject(AssetXDocument, true);			
				}
				catch (Exception ex)
				{
					ExceptionDialog.Instance("Failed populate assets!", ex);
				}
			}
		}
		catch (Exception ex)
		{
			ExceptionDialog.Instance("Failed to find asset folder!", ex);
		}
		
	}
	public static XDocument CreateNewAssetXML(string AssetType, string AssetName)
	{
		//TODO: Check if already existing, error handling?

		XDocument BaseDoc = StormworksTileBase.CreateEmptyTileDefinition();
		BaseDoc.Root.Add(new XElement("MalletAssetName", AssetName));
		BaseDoc.Save($"{AssetEditorState.AssetStorageDirectory}/{AssetName}.malletasset");
		return BaseDoc;
	}
	public void CreateNewAssetObject(XDocument xDoc, bool isPopulated)
	{
		var _AssetObject = AssetObject.Instantiate() as AssetObjectController;
		AssetContainer.AddChild(_AssetObject);
		
		_AssetObject.InititiateAssetObject("MALLETASSET", xDoc.Root.Element("MalletAssetName").Value);
		if (!isPopulated)
		{
			// AssetEditorState.NotifyTargetAssetChanged(_AssetObject);
			_AssetObject.EditAsset.ButtonPressed = true;
		}
		
	}
}
