using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Singletons;


public partial class SelectedProjectHeader : RichTextLabel
{

	public override void _Ready()
	{
		Text = $"Project Selected: {EditorState.ActiveProjectName}";
		ProjectState.ArtificalSceneChanged += ChangedScene;
		AssetEditorState.TargetAssetChanged += NewAssetSelected;
	}

	public override void _ExitTree()
	{
		ProjectState.ArtificalSceneChanged -= ChangedScene;
		AssetEditorState.TargetAssetChanged -= NewAssetSelected;
	}

	private void NewAssetSelected(AssetObjectController asset)
	{
		var newName = "None";
		if (ProjectState.CurrentArtificalScene is AssetEditorRoot  && asset != null )
		{
			newName = asset.Name;
		}
		Text = $"Asset Selected: {newName}";
	}

	private void ChangedScene(Node3D scene)
	{
		if (scene is AssetEditorRoot)
		{
			Text = "Asset Selected: None";
		}
		else if (scene is EditorRoot)
		{
			Text = $"Project Selected: {EditorState.ActiveProjectName}";
		}
	}
}
