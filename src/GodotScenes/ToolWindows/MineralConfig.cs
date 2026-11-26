using Godot;

public partial class MineralConfig : PanelContainer
{
	[Export] public Button AddNodes;
	[Export] public Button EraseNodes;
	
	[Export] public LineEdit Density;
	[Export] public LineEdit BrushSize;
	[Export] public LineEdit BrushStrength;
	[Export] public ItemList MineralList;
}