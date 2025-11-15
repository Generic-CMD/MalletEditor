using Godot;
using Mallet.src.Classes.Editor;
using System;

public partial class Camera : PanelContainer
{
	[Export] private LineEdit HorizontalSensitivity;
	[Export] private LineEdit VerticalSensitivity;
	[Export] private LineEdit ZoomSpeed;
	[Export] private CheckBox HorizontalInvert;
	[Export] private CheckBox VerticalInvert;
	[Export] private Button Save;

	public override void _Ready()
	{
		var json = MalletConfigJSONManager.DeserializeJSON();
		HorizontalSensitivity.Text = json.HorizontalSensitivity.ToString();
		VerticalSensitivity.Text = json.VerticalSensitivity.ToString();
		ZoomSpeed.Text = json.CameraZoom.ToString();
		HorizontalInvert.ButtonPressed = (bool)json.HorizontalInvert;
		HorizontalInvert.ButtonPressed = (bool)json.VerticalInvert;
		Save.Pressed += () => MalletConfigJSONManager.SerializeJSON(null,null,HorizontalSensitivity.Text.ToFloat(), VerticalSensitivity.Text.ToFloat(), ZoomSpeed.Text.ToFloat(), HorizontalInvert.ButtonPressed, HorizontalInvert.ButtonPressed);
	}
}
