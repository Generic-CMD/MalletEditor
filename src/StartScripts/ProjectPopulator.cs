using System.IO;
using Godot;
using Mallet.src.Classes.Resources;

public partial class ProjectPopulator : VBoxContainer
{
	[Export] private Control Container;
	private string ProjectDirectory = ProjectSettings.GlobalizePath("user://projects//");
	private string[] AllProjects;
	private PackedScene ProjectNode = GodotResourceServer.Get<PackedScene>("res://src/GodotScenes/projectnode.tscn");
	public ProjectNode SelectedProject;
	public override void _Ready()
	{
		AllProjects = Directory.GetDirectories(ProjectDirectory);
		PopulateProjects();
	}

	private void PopulateProjects()
	{
		foreach (var child in Container.GetChildren())
		{
			Container.RemoveChild(child);
			child.QueueFree();
		}

		var buttonGroup = new ButtonGroup()
		{
			AllowUnpress = true
		};
		foreach (var project in AllProjects)
		{
			if (!File.Exists(project.PathJoin("project.json"))) continue;
			var projectNode = ProjectNode.Instantiate();
			var projectProperties = projectNode as ProjectNode;
			var projectName = Path.GetFileNameWithoutExtension(project);
			projectProperties.Name = projectName;
			projectProperties.NameLabel.Text = projectName;
			projectProperties.CreatedLabel.Text = File.GetCreationTime(project).ToString("dd/MM/yyyy");
			projectProperties.Button.ButtonGroup = buttonGroup;
			projectProperties.NewProjectNodeSelected += ProjectButtonToggled;
			projectProperties.NodeDeleted += (ProjectNode node) => PopulateProjects();
			Container.AddChild(projectNode);
		}
	}

	private void ProjectDeleted(ProjectNode node)
	{
		RemoveChild(node);
	}

	private void ProjectButtonToggled(ProjectNode node)
	{
		if (node.Button.ButtonPressed == false)
		{
			if (SelectedProject == node)
			{
				SelectedProject = null;
			}
			return;
		}
		SelectedProject = node;
	}
}
