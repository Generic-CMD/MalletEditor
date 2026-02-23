using Godot;
using System;

public partial class ExceptionDialogDetailsButton : Button
{
	[Export] private Control details;
	public override void _Ready()
	{
		var upIcon = GD.Load<Texture2D>("res://icons/arrowr_icon.svg");
		var downIcon = GD.Load<Texture2D>("res://icons/arrowd_icon.svg");
		Toggled += (bool state) => { Icon = state == false ? upIcon : downIcon; details.Visible = state; };
	}
}
