using Godot;
using Mallet.src.Classes.Editor;
using System;

public partial class Editor : PanelContainer
{
	[Export] private LineEdit CullingDistance;
	[Export] private OptionButton TreeQuality;
	[Export] private OptionButton TreeModel;
	[Export] private Button Save;

	public override void _Ready()
	{
		GD.Print(GetTree());
		if (GetTree().CurrentScene.Name != "editor")
		{
			CullingDistance.Editable = false;
			TreeQuality.Disabled = true;
			TreeModel.Disabled = true;
			return;
		}
		var json = MalletProjectJSONManager.DeserializeJSON();
		CullingDistance.Text = json.CullStartDistance.ToString();
		TreeQuality.Selected = (int)json.TreeQuality;
		TreeModel.Selected = (int)json.TreeModel;

		Save.Pressed += () => MalletProjectJSONManager.SerializeJSON(null, null, CullingDistance.Text.ToFloat(), (TreeQualityType)TreeQuality.Selected, (TreeModelType)TreeModel.Selected);
	}
}
