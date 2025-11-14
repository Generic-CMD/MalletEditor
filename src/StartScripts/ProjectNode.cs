using Godot;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Singletons;
using Microsoft.VisualBasic.FileIO;
using System;
using System.IO;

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
		var window = new UserActionWindows.ConfirmationWindow($"Are you sure you want to delete the project ({Name})? You can only recover the project through the recycle bin!");
		AddChild(window);
		window.GetOkButton().Pressed += DeleteAsset;
	}

	private void DeleteAsset()
	{
		var projectDirectory = ProjectSettings.GlobalizePath("user://projects//").PathJoin(Name);
		var modDirectory = ProjectSettings.GlobalizePath($@"{EditorPreferences.StormworksAppDataDirectory}\\data\\mods\\").PathJoin(Name);
		if (!(Directory.Exists(projectDirectory) && Directory.Exists(modDirectory)))
		{
			var warning = new UserActionWindows.AcceptWindow($"The project directory could not be found! Cancelling action.");
			AddChild(warning);
			return;
		}																
		FileSystem.DeleteDirectory(projectDirectory,UIOption.OnlyErrorDialogs,RecycleOption.SendToRecycleBin); //using filesystem because i dont believe file.delete supports recycle
		FileSystem.DeleteDirectory(modDirectory, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
		NodeDeleted.Invoke(this);
	}

	private void ProjectToggled(bool toggledOn)
	{
		if (!toggledOn) return;
		NewProjectNodeSelected.Invoke(this);
	}
}
