using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Singletons;

public partial class EnsureAssetSelected : PanelContainer
{
	public override void _Ready()
	{
		AssetEditorState.TargetAssetChanged += NewAssetSelected;
		ProjectState.ArtificalSceneChanged += NewScene;
	}

	public override void _ExitTree()
	{
		AssetEditorState.TargetAssetChanged -= NewAssetSelected;
		ProjectState.ArtificalSceneChanged -= NewScene;
	}

	private void NewScene(Node3D d)
	{
		CheckVisible();
	}

	private void NewAssetSelected(AssetObjectController controller)
	{
		CheckVisible();
	}

	private void CheckVisible()
	{
		if (AssetEditorState.SelectedAsset == null && ProjectState.CurrentArtificalScene is AssetEditorRoot)
		{
			Visible = true;
		}
		else
		{
			Visible = false;
		}
	}
}
