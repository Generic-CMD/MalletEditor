using Godot;
using System;

public partial class WindowHandler : Window
{
	public override void _Ready()
	{
		CloseRequested += () => QueueFree();
	}
}
