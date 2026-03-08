using Godot;
using Mallet.src.Classes.Dialogues;
using System;
using System.Threading;

public partial class LoadingDialog : Window, IProgress<string>
{
	[Export] private ProgressBar loadingBar;
	[Export] private Label eventLabel;
	[Export] private AnimatedSprite2D loadingAnimation;
	private int totalEvents;
	private int completedEvents;
	private SynchronizationContext synchronizationContext;
	private SendOrPostCallback updateCallback;
	private LoadingDialog()
	{
		synchronizationContext = GodotSynchronizationContext.Current ?? new SynchronizationContext();
		updateCallback = new SendOrPostCallback(Update);
	}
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
	private void Update(object? state)
	{
		IncrementEvents();
		if (!IsNodeReady()) return; //Ignore reports when this node is not ready since we can't show anything
		eventLabel.Text = (string)state ?? "No Event?";
		loadingBar.Value = completedEvents / (float)totalEvents;
	}
	public void Report(string value)
	{
		//CallDeferred(MethodName.Update, value);
		synchronizationContext.Post(updateCallback, value);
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
