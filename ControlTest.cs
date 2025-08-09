using Godot;
using Mallet.src.Classes.Editor;
using System;

public partial class ControlTest : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        var a = new PropertyMenu();
        GetParent().AddChild(a);
		a.SetSelected(GetNode<MeshInstance3D>("../MeshInstance3D3"));
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
