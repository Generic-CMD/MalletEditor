using System;
using Godot;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;
public partial class FileHander : PopupMenu
{
	[Export]
	private StormworksScene stormworksScene;
	[Export] private Node3D SceneRoot;
	public override void _Ready()
	{
		IdPressed += ItemWasPressed;
	}
	public enum FileMenuTabs
	{
		Save,
		Discard,
		ReturnTo,
		Settings
	}
	private void ItemWasPressed(long id)
	{
		switch ((FileMenuTabs)id)
		{
			case FileMenuTabs.Save:
				try
				{
					stormworksScene.Save();
				}
				catch (Exception ex)
				{
					ExceptionDialouge.Instance("Failed to save project!", ex);
				}
				return;
			case FileMenuTabs.Discard:
				return;
			case FileMenuTabs.ReturnTo:
				//TODO: Ensure anything that needs to be set to nothing is, ie does editorstate.selected tiles need to be?
				UserActionDialog.Instance("Are you sure you want to close the editor? Any unsaved progress will be lost!", () => GetTree().ChangeSceneToFile("res://src/GodotScenes/selector.tscn"));
				return;
			case FileMenuTabs.Settings:
				var window = GD.Load<PackedScene>("res://src/GodotScenes/SettingsWindow.tscn").Instantiate();
				SceneRoot.AddChild(window);
				return;
		}
	}
}
