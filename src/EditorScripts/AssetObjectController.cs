using System;
using System.IO;
using System.Runtime.CompilerServices;
using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Singletons;

internal partial class ConfirmDeletion : ConfirmationDialog
{
    internal ConfirmDeletion()
    {
        DialogText = "Are you sure you want to delete this asset? You cannot undo this!";
        Size = new Vector2I(520, 100);
        InitialPosition = WindowInitialPosition.CenterMainWindowScreen;
        Visible = true;
    }
}

public partial class AssetObjectController : PanelContainer
{
    private Node AssetObjectRoot;
    private LineEdit AssetNameObject;
    private Label AssetTypeLabel;
    private Button AddAssetToProject;
    private Button Preview;
    private Button DeleteAssetFromProject;
    private PanelContainer ViewportContainer;
    private SubViewport AssetSubViewport;
    public string AssetDirectory {  get; set; }

    public string AssetSaveFilePath { get; set; }
    public override void _Ready()
    {
        var root = GetNode("VBoxContainer");
        AssetObjectRoot = root.GetNode("HorizontalOrganizer");
        AssetNameObject = AssetObjectRoot.GetNode<LineEdit>("AssetName");
        AssetTypeLabel = AssetObjectRoot.GetNode<Label>("AssetType");
        AddAssetToProject = AssetObjectRoot.GetNode<Button>("AddToProject");
        Preview = AssetObjectRoot.GetNode<Button>("Preview");
        DeleteAssetFromProject = AssetObjectRoot.GetNode<Button>("DeleteAsset");
        DeleteAssetFromProject.Pressed += DeleteThisAsset;
        ViewportContainer = root.GetNode<PanelContainer>("AssetPreviewContainer");
        AssetSubViewport = ViewportContainer.GetNode<SubViewport>("PreviewViewport/SubViewport");
        Preview.Toggled += PreviewToggle;
    }

    private void PreviewToggle(bool toggledOn)
    {
        ViewportContainer.Visible = toggledOn; 
    }

    private void DeleteThisAsset()
    {
        var _ConfirmationDialog = new ConfirmDeletion();
        AddChild(_ConfirmationDialog);
        _ConfirmationDialog.GetOkButton().Pressed += DeleteConfirmed;
    }

    private void DeleteConfirmed()
    {
        File.Delete(AssetSaveFilePath);
        QueueFree();
    }

    public void InititiateAssetObject(string AssetType, string AssetName, string ProvidedAssetDirectory)
    {
        AssetTypeLabel.Text = AssetType;
        AssetNameObject.Text = AssetName;
        AssetDirectory = ProvidedAssetDirectory;
        AssetSaveFilePath = ProjectSettings.GlobalizePath($"user://Projects//{EditorState.ActiveProjectName}//assets//{AssetName}.json");
        Camera3D Camera = AssetSubViewport.GetCamera3D();
        if (AssetType.ToLower() == "mesh")
        {
            var NewMesh = new StormworksMesh()
            {
                RomPath = ProvidedAssetDirectory
            };
            NewMesh.LoadMesh(ProvidedAssetDirectory);
            AssetSubViewport.AddChild(NewMesh);
            var MeshBox = NewMesh.Mesh.GetAabb();
            NewMesh.Position = new Vector3(0, 2, 0);
            var NewZ = Mathf.Max(MeshBox.Size.X, Mathf.Max(MeshBox.Size.Y, MeshBox.Size.Z));
            Camera.Position = new Vector3(0, 0, NewZ + 5);


        }
    }


   
}

    