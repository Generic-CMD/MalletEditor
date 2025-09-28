using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Singletons;
using System;
using System.IO;
using System.Threading.Tasks;

internal partial class AssetDialog : FileDialog
{
    internal AssetDialog()
    {
        UseNativeDialog = true;
        Access = FileDialog.AccessEnum.Filesystem;
        FileMode = FileDialog.FileModeEnum.OpenFile;
        Title = "Select File to Add";
        OkButtonText = "Select File";
        Filters = ["*.mesh","*.malletasset"];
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
    public override void _Ready()
    {
        AssetObject = GD.Load<PackedScene>("res://AssetObject.tscn");
        ProjectAssetDirectory = ProjectSettings.GlobalizePath($"user://projects//{EditorState.ActiveProjectName}//assets");
        AssetContainer = GetNode<VBoxContainer>("AssetScroll/AssetContainer");

        AddAsset = GetNode<Button>("ButtonContainer/AddAssetButton");
        ImportAsset = GetNode<Button>("ButtonContainer/ImportAsset");

        AddAsset.Pressed += AddNewButtonPressed;
        ImportAsset.Pressed += ImportAssetButtonPressed;

        PopulateAssetManager();
        //TODO: check if exists and throw error if not..
    }

    private void ImportAssetButtonPressed()
    {
        //TODO: Implement
        throw new NotImplementedException();
    }

    #region Handling for adding new assets
    private void AddNewButtonPressed()
    {
        var _NewAssetDialog = new AssetDialog();
        _NewAssetDialog.FileSelected += AssetSelected;
        //_NewAssetDialog.QueueFree();
    }
    private void AssetSelected(string path)
    {
        GD.Print($"Asset selected at path {path}");
        var NewJSON = CreateNewAssetJSON(path.GetExtension().ToUpper(), Path.GetFileNameWithoutExtension(path), path);
        CreateNewAssetObject(NewJSON);
    }
    #endregion
    public void PopulateAssetManager()
    { 
        var AssetFiles = Directory.GetFiles(ProjectAssetDirectory);
        //TODO: maybe thread this, depending on how long it takes
        foreach (var AssetFile in AssetFiles)
        {
            //TODO: Upgrade this to check if it is an asset JSON, not just a json file
            if (AssetFile.GetExtension().ToLower() != "json") continue;
            var AssetName = Path.GetFileNameWithoutExtension(AssetFile);
            var DeserializedAssetJSON = MalletAssetJSONManager.DeserializeJSON(AssetName);
            CreateNewAssetObject(DeserializedAssetJSON);
        }
    }
    public AssetJSON CreateNewAssetJSON(string AssetType, string AssetName, string ProvidedAssetDirectory)
    {
        MalletAssetJSONManager.CreateEmptyJSON(AssetName);
        var GeneratedJSON = MalletAssetJSONManager.SerializeJSON(AssetType, AssetName, ProvidedAssetDirectory);
        return GeneratedJSON;
    }
    public void CreateNewAssetObject(AssetJSON JSON)
    {
        var _AssetObject = AssetObject.Instantiate() as AssetObjectController;
        AssetContainer.AddChild(_AssetObject);
        _AssetObject.InititiateAssetObject(JSON.AssetType, JSON.AssetName, JSON.AssetDirectory);
    }
}
