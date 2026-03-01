using Godot;
using System;

public partial class SettingsSaveHandler : HBoxContainer
{
	public static Action RequestSaveSettings;
	public static Action OnSettingsSaved;
	[Export] Button SaveButton;
	[Export] Window Parent;
	public override void _Ready()
	{
		SaveButton.Pressed += () =>
		{
			RequestSaveSettings.Invoke();
			OnSettingsSaved.Invoke();
			Parent.QueueFree();

		};
	}
}
