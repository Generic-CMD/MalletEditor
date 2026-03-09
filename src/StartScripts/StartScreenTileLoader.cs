using System;
using System.IO;
using System.Linq;
using Godot;
using Mallet.src.Classes.Tile;
using Mallet.src.Singletons;
public partial class StartScreenTileLoader : Node3D
{
	private string TileDirectory;
	public void SelectRandomTile()
	{
		TileDirectory = $"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles";
		string[] AllFiles = Directory.GetFiles(TileDirectory, "*.xml");
		Random RandomClass = new();

		string[] ExcludedKeywords = ["moon", "track", "island_33", "mega_island", "arid_island", "arctic", "volcanic","island_42_volcano","ice_shelf","instances","seabed","blank","instance"];

		string RandomSelection;
		do
		{
			RandomSelection = AllFiles[RandomClass.Next(AllFiles.Length)];
		}
		while (ExcludedKeywords.Any(RandomSelection.Contains));

		var stormworksTile = StormworksTile.LoadFromXML(RandomSelection);
		AddChild(stormworksTile);
	}
}

