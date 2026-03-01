using Godot;
using System;

public partial class SettingsNavigator : VBoxContainer
{
	[Export] Button[] Buttons;
	[Export] Control[] Panels;

	public override void _Ready()
	{
		for (int i = 0; i < Buttons.Length; i++)
		{
			int index = i; //may seem stupid but must be saved to memory for lambda to function
			Buttons[index].Toggled += (bool state) => Panels[index].Visible = state;
		}
	}
}