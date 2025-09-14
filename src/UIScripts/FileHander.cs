using Godot;
using Mallet.src.Classes.ObjectModels;
public partial class FileHander : PopupMenu
{
	private PopupMenu FileButton;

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
		switch((FileMenuTabs)id)
		{
			case FileMenuTabs.Save:
				var stormworksScene = GetNode<StormworksScene>("/root/Root/Environment/StormworksScene");
				stormworksScene.Save();
				return;
			case FileMenuTabs.Discard:
				return;
			case FileMenuTabs.ReturnTo:
				return;
			case FileMenuTabs.Settings:
				var SettingsContainer = GetNode<CanvasLayer>("/root/Root/EditorSettings");
				SettingsContainer.Visible = !SettingsContainer.Visible;
				return;
		}
	}
}
