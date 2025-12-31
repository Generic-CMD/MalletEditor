using Godot;
using System;

public partial class ArrayConfig : PanelContainer
{
	[Export] public LineEdit Count;
	[Export] public LineEdit OffsetX;
	[Export] public LineEdit OffsetY;
	[Export] public LineEdit OffsetZ;
	[Export] public Label Selected;
	[Export] public Button ArrayButton;
}
