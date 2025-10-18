using System;
using Godot;

public partial class RightPanelSlideController : PanelContainer
{
	[Export]
	private TextureButton button;

	[Export]
	private PanelContainer contentPanel;

	public override void _Ready()
	{
		button = button ?? throw new MissingNodeReferenceException("SidePanel visibility toggle");
		button.Toggled += SlideButtonToggled;

		contentPanel = contentPanel ?? throw new MissingNodeReferenceException("SidePanel content container");
	}

	private void SlideButtonToggled(bool toggledOn)
	{
		if (toggledOn)
		{
			contentPanel.Show();
		}
		else
		{
			contentPanel.Hide();
		}
	}
}
