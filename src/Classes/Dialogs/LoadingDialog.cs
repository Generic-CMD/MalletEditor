using Godot;
using Mallet.src.Classes.Dialogues;
using System;

public partial class LoadingDialog : Window, IProgress<string>
{
	[Export] private ProgressBar loadingBar;
	[Export] private Label eventLabel;
	[Export] private AnimatedSprite2D loadingAnimation;
	private int totalEvents;
	private int completedEvents;
	public override void _Ready()
	{
		loadingBar = loadingBar ?? throw new MissingNodeReferenceException("bar");
		eventLabel = eventLabel ?? throw new MissingNodeReferenceException("eventLabel");
		loadingAnimation = loadingAnimation ?? throw new MissingNodeReferenceException("loadingAnimation");

		loadingAnimation.Play();
	}
	private void IncrementEvents()
	{
		completedEvents++;
		if (completedEvents == totalEvents)
		{
			QueueFree();
		}
	}
	public void Report(string value)
	{
		IncrementEvents();
		if (!IsNodeReady()) return; //Ignore reports when this node is not ready since we can't show anything
		eventLabel.Text = value;
		loadingBar.Value = completedEvents / (float)totalEvents;
	}
	public static LoadingDialog Instance(int numberOfEvents)
	{
		var loadingDialog = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/Dialogs/LoadingDialog.tscn").Instantiate<LoadingDialog>();
		loadingDialog.totalEvents = numberOfEvents;
		var tree = Engine.GetMainLoop() as SceneTree;
		tree.Root.AddChild(loadingDialog);
		return loadingDialog;
	}


}
