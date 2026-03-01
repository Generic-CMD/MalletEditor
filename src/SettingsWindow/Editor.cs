using Godot;
using Mallet.src.Classes.Editor;

public partial class Editor : Button
{
	[Export] private OptionButton TreeQuality;
	[Export] private Slider BrightnessSlider;
	 

	public override void _Ready()
	{


		if (GetTree().CurrentScene.Name != "editor")
		{
			TreeQuality.Disabled = true;
			return;
		}
		var json = MalletProjectJSONManager.DeserializeJSON();
		TreeQuality.Selected = (int)json.TreeQuality;
		var configJson = MalletConfigJSONManager.DeserializeJSON();
		BrightnessSlider.Value = (float)configJson.EditorBrightness;
		SettingsSaveHandler.RequestSaveSettings += OnSave;

	}
	public override void _ExitTree()
	{
		SettingsSaveHandler.RequestSaveSettings -= OnSave;
	}
	private void OnSave()
	{
		MalletProjectJSONManager.SerializeJSON(quality: (TreeQualityType)TreeQuality.Selected);
		MalletConfigJSONManager.SerializeJSON(brightness: (float)BrightnessSlider.Value);
	}
}
