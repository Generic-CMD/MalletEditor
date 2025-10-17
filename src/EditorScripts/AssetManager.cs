using System.IO;
using System.Media;
using System.Timers;
using System.Xml.Linq;
using Godot;
using Mallet.src.Classes.ObjectModels;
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
internal partial class AssetExistsDialog : Godot.AcceptDialog
{
    internal AssetExistsDialog()
    {
        DialogText = "This name is already in use! Please choose a different name";
        InitialPosition = WindowInitialPosition.CenterMainWindowScreen;
        Visible = true;
    }

}

public partial class AssetManager : VBoxContainer
{
    private PackedScene AssetObject;
    private VBoxContainer AssetContainer;
    private Button AddAsset;
    private Button ImportAsset;
    private string ProjectAssetDirectory;
    private HBoxContainer NewAssetInfoContainer;
    private LineEdit NewAssetNameLineEdit;
    private Button SubmitedNewName;
    public override void _Ready()
    {
        AssetObject = GD.Load<PackedScene>("res://AssetObject.tscn");
        ProjectAssetDirectory = ProjectSettings.GlobalizePath($"user://projects//{EditorState.ActiveProjectName}//assets");
        AssetContainer = GetNode<VBoxContainer>("AssetScroll/AssetContainer");

        AddAsset = GetNode<Button>("ButtonContainer/AddAssetButton");
        AddAsset.Disabled = true;
        ImportAsset = GetNode<Button>("ButtonContainer/ImportAsset");

        AddAsset.Pressed += AddNewButtonPressed;
        ImportAsset.Pressed += ImportAssetButtonPressed;
        ProjectState.ArtificalSceneChanged += SceneChanged;
        NewAssetInfoContainer = GetNode<HBoxContainer>("/root/Root/MainEditorUI/RightScreenPanel/HBoxContainer/BackgroundPanel/VBoxContainer/AssetManagerContainer/Constructor/NewAssetArgs");
        NewAssetNameLineEdit = NewAssetInfoContainer.GetNode<LineEdit>("LineEdit");
        SubmitedNewName = NewAssetInfoContainer.GetNode<Button>("Submit");
        SubmitedNewName.Pressed += NewNameSubmited;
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
        var _NewAssetDialog = new AssetDialog();
        _NewAssetDialog.FileSelected += AssetSelected;
    }

    #region Handling for adding new assets
    private void AddNewButtonPressed()
    {
        NewAssetInfoContainer.Visible = true;
        var HideTimer = new Godot.Timer()
        {
            WaitTime = 30,
            OneShot = true,
            Autostart = true
        };
        HideTimer.Timeout += () =>
        {
            NewAssetInfoContainer.Visible = false;
            HideTimer.QueueFree();
        };
        AddChild(HideTimer);

    }
    private void NewNameSubmited()
    {
        NewAssetInfoContainer.Visible = false;
        var NewName = NewAssetNameLineEdit.Text;
        NewAssetNameLineEdit.Text = "";
        if (File.Exists($"{AssetEditorState.AssetStorageDirectory}/{NewName}.malletasset"))
        {
            var ExistsDialog = new AssetExistsDialog();
            AddChild(ExistsDialog);
            return;
        }
        var NewXDoc = CreateNewAssetXML("MALLETASSET", NewName);
        CreateNewAssetObject(NewXDoc);
    }

    private void AssetSelected(string path)
    {
        GD.Print($"Asset selected at path {path}");
        var NewXDoc = CreateNewAssetXML(path.GetExtension().ToUpper(), Path.GetFileNameWithoutExtension(path));
        CreateNewAssetObject(NewXDoc);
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
            var AssetXDocument = XDocument.Load(AssetFile);
            CreateNewAssetObject(AssetXDocument);
        }
    }
    public static XDocument CreateNewAssetXML(string AssetType, string AssetName)
    {
        //TODO: Check if already existing, error handling?

        XDocument BaseDoc = StormworksTile.CreateEmptyTileDefinition();
        var DataElement = new XElement("MalletData");
            DataElement.Add(new XElement("Type", AssetType));
            DataElement.Add(new XElement("Name", AssetName));
            BaseDoc.Root.Add(DataElement);
        BaseDoc.Save($"{AssetEditorState.AssetStorageDirectory}/{AssetName}.malletasset");
        return BaseDoc;
    }
    public void CreateNewAssetObject(XDocument xDoc)
    {
        var _AssetObject = AssetObject.Instantiate() as AssetObjectController;
        AssetContainer.AddChild(_AssetObject);
        var Data = xDoc.Root.Element("MalletData");
        GD.Print(Data.Element("Type").Value);
        GD.Print(Data.Element("Name").Value);
        _AssetObject.InititiateAssetObject(Data.Element("Type").Value, Data.Element("Name").Value);
    }
}
