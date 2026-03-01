using Godot;
using Mallet.src.Classes.Editor;
using System;

public partial class EnvironmentBrightness : WorldEnvironment
{
	public override void _Ready()
	{
		Environment.BackgroundEnergyMultiplier = (float)MalletConfigJSONManager.DeserializeJSON().EditorBrightness;


		SettingsSaveHandler.OnSettingsSaved +=  () =>
		{
			Environment.BackgroundEnergyMultiplier = (float)MalletConfigJSONManager.DeserializeJSON().EditorBrightness;

		};
	}
}
