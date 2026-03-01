using Godot;
using System;

public partial class KeybindWindow : Window
{
	public override void _Ready()
	{
		CloseRequested += () => QueueFree();
	}
}
