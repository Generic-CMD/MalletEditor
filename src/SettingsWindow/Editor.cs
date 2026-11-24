using Godot;
using Mallet.src.Classes.Editor;

public partial class Editor : Button
{
	[Export] private OptionButton TreeQuality;
	[Export] private Slider BrightnessSlider;
	[Export] private CheckButton AutosaveToggle;
	[Export] private Slider AutosaveIntervalSlider;
	 
 
	public override void _Ready()
	{


		if (GetTree().CurrentScene.Name != "editor")
		{
			Disabled = true;
			return;
		}
		var json = MalletProjectJSONManager.DeserializeJSON();
		TreeQuality.Selected = (int)json.TreeQuality;
		BrightnessSlider.Value = (float)json.EditorBrightness;
		AutosaveIntervalSlider.Value = (float)json.AutosaveInterval;
		AutosaveToggle.ButtonPressed = (bool)json.Autosave;
		SettingsSaveHandler.RequestSaveSettings += OnSave;

	}
	public override void _ExitTree()
	{
		SettingsSaveHandler.RequestSaveSettings -= OnSave;
	}
	private void OnSave()
	{
		MalletProjectJSONManager.SerializeJSON(quality: (TreeQualityType)TreeQuality.Selected);
		MalletProjectJSONManager.SerializeJSON(brightness: (float)BrightnessSlider.Value);
		MalletProjectJSONManager.SerializeJSON(autosave: AutosaveToggle.ButtonPressed);
		MalletProjectJSONManager.SerializeJSON(autosaveinterval: (float)AutosaveIntervalSlider.Value);
	}
}
