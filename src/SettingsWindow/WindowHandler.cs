using Godot;
using Mallet.src.Singletons;
using System;

public partial class WindowHandler : Window
{
	[Export] private Button Save;
	public override void _Ready()
	{
		CloseRequested += () => QueueFree();
		Save.Pressed += () => EditorPreferences.NotifyPreferencesChanged(this);
	}
}
