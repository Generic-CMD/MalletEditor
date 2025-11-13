using Godot;
using System;
using System.IO;

public partial class ProjectNode : PanelContainer
{
	[Export] public Label NameLabel;
	[Export] public Label CreatedLabel;
	[Export] public Button Button;

	public event Action<ProjectNode> NewProjectNodeSelected;

	public override void _Ready()
	{
		Button.Toggled += ProjectToggled;
	}

	private void ProjectToggled(bool toggledOn)
	{
		if (!toggledOn) return;
		NewProjectNodeSelected.Invoke(this);
	}
}
