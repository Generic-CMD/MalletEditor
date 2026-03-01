using System.Runtime.CompilerServices;
using Godot;
using Mallet.src.Classes.Editor;

public partial class Camera : Button
{
	[Export] private Slider HorizontalSensitivity;
	[Export] private Slider VerticalSensitivity;
	[Export] private Slider ZoomSpeed;
	[Export] private CheckButton HorizontalInvert;
	[Export] private CheckButton VerticalInvert;

	public override void _Ready()
	{
		var json = MalletConfigJSONManager.DeserializeJSON();
		HorizontalSensitivity.Value = (float) json.HorizontalSensitivity;
		VerticalSensitivity.Value = (float)json.VerticalSensitivity;
		ZoomSpeed.Value = (float)json.CameraZoom;
		HorizontalInvert.ButtonPressed = (bool)json.HorizontalInvert;
		VerticalInvert.ButtonPressed = (bool)json.VerticalInvert;
		SettingsSaveHandler.RequestSaveSettings += OnSave;
	}
	private void OnSave()
	{
		MalletConfigJSONManager.SerializeJSON(horizSens: (float)HorizontalSensitivity.Value, vertSens: (float)VerticalSensitivity.Value, camZoom: (float)ZoomSpeed.Value, horizInvert: HorizontalInvert.ButtonPressed, vertInvert: VerticalInvert.ButtonPressed);
	}
	public override void _ExitTree()
	{
		SettingsSaveHandler.RequestSaveSettings -= OnSave;
	}
}
