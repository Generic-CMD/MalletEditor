using System.IO;
using System.Media;
using System.Timers;
using System.Xml.Linq;
using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using Mallet.src.Static;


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
		var fieldWindow = GD.Load<PackedScene>("res://src/GodotScenes/FieldWindow.tscn").Instantiate() as FieldWindow; // TODO: implement in user action window
		AddChild(fieldWindow);

		fieldWindow.Title = "Mallet Editor";
		fieldWindow.Label.Text = "Please provide a unique name for the new asset!";

		fieldWindow.UserInputSubmitted += CreateNewAssetContainer;

	}
    private void CreateNewAssetContainer(string UserInput)
    {
        var NewName = UserInput;
        if (File.Exists($"{AssetEditorState.AssetStorageDirectory}/{NewName}.malletasset"))
        {
			var warning = new UserActionWindows.AcceptWindow("There is already an asset with this name!");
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
        var AssetFiles = Directory.GetFiles(ProjectAssetDirectory);
        //TODO: maybe thread this, depending on how long it takes
        foreach (var AssetFile in AssetFiles)
        {
            //TODO: Upgrade this to check if it is an asset JSON, not just a json file
            if (AssetFile.GetExtension().ToLower() != "malletasset") continue;
            var AssetName = Path.GetFileNameWithoutExtension(AssetFile);
            var AssetXDocument = IntermediateTileXMLConverter.FromStormworksRepresentation(AssetFile);
            CreateNewAssetObject(AssetXDocument, true);
        }
    }
    public static XDocument CreateNewAssetXML(string AssetType, string AssetName)
    {
        //TODO: Check if already existing, error handling?

        XDocument BaseDoc = StormworksTile.CreateEmptyTileDefinition();
			BaseDoc.Root.Add(new XElement("MalletAssetName", AssetName));
        BaseDoc.Save($"{AssetEditorState.AssetStorageDirectory}/{AssetName}.malletasset");
        return BaseDoc;
    }
    public void CreateNewAssetObject(XDocument xDoc,bool isPopulated)
    {
        var _AssetObject = AssetObject.Instantiate() as AssetObjectController;
        AssetContainer.AddChild(_AssetObject);
        _AssetObject.InititiateAssetObject("MALLETASSET", xDoc.Root.Element("MalletAssetName").Value);
		if (!isPopulated) AssetEditorState.NotifyTargetAssetChanged(_AssetObject);
    }
}
