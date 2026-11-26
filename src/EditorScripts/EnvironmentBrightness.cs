using Godot;
using Mallet.src.Classes.Editor;
using System;

public partial class EnvironmentBrightness : WorldEnvironment
{
	public override void _Ready()
	{
		Environment.BackgroundEnergyMultiplier = (float)MalletProjectJSONManager.DeserializeJSON().EditorBrightness;


		SettingsSaveHandler.OnSettingsSaved +=  () =>
		{
			Environment.BackgroundEnergyMultiplier = (float)MalletProjectJSONManager.DeserializeJSON().EditorBrightness;

		};
	}

	public override void _ExitTree()
	{
		base._ExitTree();
	}
}
