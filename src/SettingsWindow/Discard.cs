using Godot;
using System;

public partial class Discard : Button
{
	[Export] private Window ParentWindow;

	public override void _Ready()
	{
		Pressed += () => ParentWindow.QueueFree();
	}
}
