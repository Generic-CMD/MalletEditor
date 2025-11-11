using Godot;
using System;

public partial class BottomPanelHide : TextureButton
{
	[Export]
	private Control Panel;
	public override void _Ready()
	{
		Pressed += isPressed;
	}

	private void isPressed()
	{
		Panel.Visible = !Panel.Visible;
	}
}
