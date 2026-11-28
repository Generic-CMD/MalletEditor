using System;
using Gizmo3DPlugin;
using Godot;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.Resources;
using Mallet.src.Singletons;
public partial class FileHander : PopupMenu
{
	[Export]
	private StormworksScene stormworksScene;
	[Export] private Node3D SceneRoot;
	[Export] private MalletSaveManager SaveManager;
	[Export] private Gizmo3D Gizmo;
	public override void _Ready()
	{
		IdPressed += ItemWasPressed;
	}
	public enum FileMenuTabs
	{
		Save,
		Discard,
		ReturnTo,
		ReloadTiles,
		Settings
	}



	private void ItemWasPressed(long id)
	{
		switch ((FileMenuTabs)id)
		{
			case FileMenuTabs.Save:
				SaveManager.SaveCurrent();
				return;
			case FileMenuTabs.Discard:
				return;
			case FileMenuTabs.ReturnTo:
				//TODO: Ensure anything that needs to be set to nothing is, ie does editorstate.selected tiles need to be?
				UserActionDialog.Instance("Are you sure you want to close the editor? Any unsaved progress will be lost!",OnConfirmReturn);
				return;
			case FileMenuTabs.ReloadTiles:
				try
				{
					UserActionDialog.Instance(
						"Are you sure you want to reload the editor? Any unsaved progress will be lost!",
						() =>
						{
							StormworksResourceServer.ClearCache();
							stormworksScene.ReloadTiles(); NotificationDialog.Instance("Tiles Reloaded!");
						});
				}
				catch (Exception ex)
				{
					ExceptionDialog.Instance("Failed to reload tiles! Restored old tiles to scene.", ex);
				}
				break;
			case FileMenuTabs.Settings:
				var window = GD.Load<PackedScene>("res://src/GodotScenes/SettingsWindow.tscn").Instantiate();
				SceneRoot.AddChild(window);
				return;
		}
	}
	private void OnConfirmReturn()
	{
		EditorState.LoadedTiles.Clear();
		EditorState.SelectedObjects.Clear();
		EditorState.TilesSelectable = false;
		Gizmo.ClearSelection();
		GetTree().ChangeSceneToFile("res://src/GodotScenes/selector.tscn");
	}
}
