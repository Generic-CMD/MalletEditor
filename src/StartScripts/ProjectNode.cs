using System;
using System.IO;
using Godot;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Singletons;

public partial class ProjectNode : PanelContainer
{
	[Export] public Label NameLabel;
	[Export] public Label CreatedLabel;
	[Export] public Button Button;
	[Export] public Button Delete;

	public event Action<ProjectNode> NewProjectNodeSelected;
	public event Action<ProjectNode> NodeDeleted;

	public override void _Ready()
	{
		Button.Toggled += ProjectToggled;
		Delete.Pressed += RequestDeleteAsset;
	}

	public override void _ExitTree()
	{
		Button.Toggled -= ProjectToggled;
		Delete.Pressed -= RequestDeleteAsset;
	}

	private void RequestDeleteAsset()
	{
		UserActionDialog.Instance($"Are you sure you want to delete the project ({NameLabel.Text})? You can only recover the project through the recycle bin!", () => DeleteAsset());
	}

	private void DeleteAsset()
	{
		var projectDirectory = ProjectSettings.GlobalizePath("user://projects//").PathJoin(NameLabel.Text);
		var modDirectory = ProjectSettings.GlobalizePath($@"{EditorPreferences.StormworksAppDataDirectory}//data//mods//").PathJoin(NameLabel.Text);
		if (!(Directory.Exists(projectDirectory) && Directory.Exists(modDirectory)))
		{
			ExceptionDialog.Instance($"The project directory could not be found!", new FileNotFoundException(projectDirectory));
			return;
		}
		OS.MoveToTrash(projectDirectory);
		OS.MoveToTrash(modDirectory);
		NodeDeleted.Invoke(this);
	}

	private void ProjectToggled(bool toggledOn)
	{
		if (!toggledOn) return;
		NewProjectNodeSelected.Invoke(this);
	}
}
