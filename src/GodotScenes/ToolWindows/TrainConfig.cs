using Godot;

namespace Mallet.GodotScenes.ToolWindows;

public partial class TrainConfig: Control
{
	[Export] public Button Import;
	[Export] public Button FileButton;

	[Export] public LineEdit Path;
	[Export] public Label Tile;
}