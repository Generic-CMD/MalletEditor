using System;
using System.IO;
using Godot;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Singletons;
using Microsoft.VisualBasic.FileIO;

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

	private void RequestDeleteAsset()
	{
		UserActionDialog.Instance($"Are you sure you want to delete the project ({Name})? You can only recover the project through the recycle bin!", () => DeleteAsset());
	}

	private void DeleteAsset()
	{
		var projectDirectory = ProjectSettings.GlobalizePath("user://projects//").PathJoin(Name);
		var modDirectory = ProjectSettings.GlobalizePath($@"{EditorPreferences.StormworksAppDataDirectory}\\data\\mods\\").PathJoin(Name);
		if (!(Directory.Exists(projectDirectory) && Directory.Exists(modDirectory)))
		{
			ExceptionDialouge.Instance($"The project directory could not be found!", new FileNotFoundException(projectDirectory));
			return;
		}
		FileSystem.DeleteDirectory(projectDirectory, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin); //using filesystem because i dont believe file.delete supports recycle
		FileSystem.DeleteDirectory(modDirectory, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
		NodeDeleted.Invoke(this);
	}

	private void ProjectToggled(bool toggledOn)
	{
		if (!toggledOn) return;
		NewProjectNodeSelected.Invoke(this);
	}
}
