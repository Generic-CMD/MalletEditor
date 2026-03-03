using Godot;

public partial class TreeConfig : PanelContainer
{
	[Export] public Button AddTrees;
	[Export] public Button EraseTrees;

	[Export] public LineEdit PlantDepth;
	[Export] public LineEdit Density;
	[Export] public LineEdit MinHeight;
	[Export] public LineEdit MaxHeight;
	[Export] public LineEdit BrushSize;

	[Export] public LineEdit BrushStrength;
}
