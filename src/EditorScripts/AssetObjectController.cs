using System;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Singletons;
using static Godot.Window;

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
internal partial class CannotSave : AcceptDialog
{
	internal CannotSave()
	{
		DialogText = "You cannot save an asset if you are not curren	tly editing it!";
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

	[Export]
	private Node3D AssetHolderViewport;

    private Button DeleteAssetFromProject;
    private Button EditAsset;
    public Button SaveAsset;
    private PanelContainer ViewportContainer;
    private SubViewport AssetSubViewport;
    public string AssetSaveFilePath { get; set; }
    public override void _Ready()
    {
		var inAssetEditor = ProjectState.CurrentArtificalScene is AssetEditorRoot;
		var root = GetNode("VBoxContainer");
        AssetObjectRoot = root.GetNode("HorizontalOrganizer");
        AssetNameObject = AssetObjectRoot.GetNode<LineEdit>("AssetName");
        AssetTypeLabel = AssetObjectRoot.GetNode<Label>("AssetType");
        AddAssetToProject = AssetObjectRoot.GetNode<Button>("AddToProject");
		AddAssetToProject.Pressed += AddAssetPressed;
        Preview = AssetObjectRoot.GetNode<Button>("Preview");
        DeleteAssetFromProject = AssetObjectRoot.GetNode<Button>("DeleteAsset");
        DeleteAssetFromProject.Pressed += DeleteThisAsset;
        ViewportContainer = root.GetNode<PanelContainer>("AssetPreviewContainer");
        AssetSubViewport = ViewportContainer.GetNode<SubViewport>("PreviewViewport/SubViewport");
        Preview.Toggled += PreviewToggle;
        EditAsset = AssetObjectRoot.GetNode<Button>("EditAsset");
        SaveAsset = AssetObjectRoot.GetNode<Button>("SaveAsset");
        SaveAsset.Disabled = !inAssetEditor;
		SaveAsset.Pressed += SaveAssetPressed;
        EditAsset.Toggled += EditAssetToggle;
        EditAsset.Disabled = !inAssetEditor;
		AddAssetToProject.Disabled = inAssetEditor;
        ProjectState.ArtificalSceneChanged += SceneChanged;
		
    }

	private void AddAssetPressed()
	{
		AssetEditorState.NotifyRequestToAddAsset(this);
	}

	private void SaveAssetPressed()
	{
		GD.Print(AssetEditorState.CurrentAsset.Name);
		GD.Print(AssetNameObject.Text);
		if (AssetNameObject.Text != AssetEditorState.CurrentAsset.Name) //HACK:: interesting thing going on here
		{
			var _cannotSave = new CannotSave();
			AddChild(_cannotSave);
			return;
		}
		AssetEditorState.CurrentAsset.SerializeAsset();
	}

	private void EditAssetToggle(bool toggledOn)
    {
		GD.Print("Edit button 1");
		if (toggledOn)
		{
			GD.Print("Attempt to edit asset");
			AssetEditorState.NotifyTargetAssetChanged(this);
		}
		else
		{
			AssetEditorState.NotifyTargetAssetChanged(null);
		}

    }
    private void SceneChanged(Node3D Scene)
    {
        if (Scene is AssetEditorRoot)
        {
            AddAssetToProject.Disabled = true;
            EditAsset.Disabled = false;
            SaveAsset.Disabled = false;
        }
        else if (Scene is EditorRoot)
        {
            AddAssetToProject.Disabled = false;
            EditAsset.Disabled = true;
            SaveAsset.Disabled = true;
        }
    }

    private void PreviewToggle(bool toggledOn)
    {
        ViewportContainer.Visible = toggledOn;
		var assetRepHolder = AssetHolderViewport as SubViewportRep;
		if (toggledOn)
		{
			assetRepHolder.RenderAsset(AssetSaveFilePath);
		}
		else
		{
			assetRepHolder.DestroyAsset();
		}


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

    public void InititiateAssetObject(string AssetType, string AssetName)
    {
        AssetTypeLabel.Text = AssetType;
        AssetNameObject.Text = AssetName;
        Name = AssetName;
        AssetSaveFilePath = ProjectSettings.GlobalizePath($"{AssetEditorState.AssetStorageDirectory}{AssetName}.malletasset");
        Camera3D Camera = AssetSubViewport.GetCamera3D();

        //    NewMesh.LoadMesh(ProvidedAssetDirectory);
        //    AssetSubViewport.AddChild(NewMesh);
        //    var MeshBox = NewMesh.Mesh.GetAabb();
        //    NewMesh.Position = new Vector3(0, 2, 0);
        //    var NewZ = Mathf.Max(MeshBox.Size.X, Mathf.Max(MeshBox.Size.Y, MeshBox.Size.Z));
        //    Camera.Position = new Vector3(0, 0, NewZ + 5);


        //}
    }


   
}

    