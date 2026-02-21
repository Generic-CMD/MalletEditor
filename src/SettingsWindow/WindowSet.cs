using System;
using System.Drawing.Design;
using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Static;

public partial class WindowSet : PanelContainer
{
	private Window MainWindow;
	private int NewWindowMode;
	[Export] private Button Save;

	[Export] private OptionButton Dropdown;
	public override void _Ready()
	{
		var oldPreferences = MalletConfigJSONManager.DeserializeJSON();
		Dropdown.Selected = (int)oldPreferences.WindowMode;
		MainWindow = GetTree().Root.GetWindow();
		Dropdown.ItemSelected += HandleWindow;
		//TODO:	pull from json
		Save.Pressed += () => MalletConfigJSONManager.SerializeJSON(windowMode: NewWindowMode);
	}

	private void HandleWindow(long index)
	{
		NewWindowMode = (int)index;
		WindowSizeResolver.InterpretWindowMode(MainWindow, NewWindowMode);
	}
}
