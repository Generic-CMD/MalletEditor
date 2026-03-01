using Godot;
using Mallet.src.Singletons;

public partial class WindowHandler : Window
{
	[Export] Button Discard;
	public override void _Ready()
	{
		CloseRequested += () => QueueFree();
		Discard.Pressed += () => QueueFree();	
	}
}
