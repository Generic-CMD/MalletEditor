using Godot;
using Mallet.src.Converters;
using System;

public partial class Button : Godot.Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Icon = StormworksMapBinConverter.FromFile(@"C:\Program Files (x86)\Steam\steamapps\common\Stormworks\rom\data\tiles\arid_island_14_4_map_geometry.bin");
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
