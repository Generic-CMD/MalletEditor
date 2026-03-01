using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Static;

public partial class WindowSet : Button
{
	private Window MainWindow;
	private int NewWindowMode;

	[Export] private OptionButton Dropdown;
	public override void _Ready()
	{
		var oldPreferences = MalletConfigJSONManager.DeserializeJSON();
		Dropdown.Selected = (int)oldPreferences.WindowMode;
		MainWindow = GetTree().Root.GetWindow();
		//TODO:	pull from json
		SettingsSaveHandler.RequestSaveSettings += OnSave;
	}
	private void OnSave()
	{
		MalletConfigJSONManager.SerializeJSON(windowMode: NewWindowMode);
		HandleWindow(Dropdown.Selected);
	}
	private void HandleWindow(long index)
	{
		NewWindowMode = (int)index;
		WindowSizeResolver.InterpretWindowMode(MainWindow, NewWindowMode);
	}
	public override void _ExitTree()
	{
		SettingsSaveHandler.RequestSaveSettings -= OnSave;
	}
	
}
	