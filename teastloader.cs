using Godot;
using Mallet.src.Converters;
using System;

public partial class teastloader : MeshInstance3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Mesh = StormworksMeshConverter.FromFile(@"C:\Program Files (x86)\Steam\steamapps\common\Stormworks\rom\meshes\island_14.mesh");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
