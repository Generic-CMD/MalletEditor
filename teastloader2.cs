using Godot;
using Mallet.src.Converters;

public partial class teastloader2 : MeshInstance3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Mesh = StormworksPhysConverter.FromFile(@"C:\Program Files (x86)\Steam\steamapps\common\Stormworks\rom\meshes\island_14_phys.phys");
		StormworksMapBinConverter.FromFile(@"C:\Program Files (x86)\Steam\steamapps\common\Stormworks\rom\data\tiles\island_43_multiplayer_base_map_geometry.bin");
		
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
