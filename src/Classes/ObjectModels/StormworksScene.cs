using Godot;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using System.IO;
using System;
using System.Xml.Linq;
using Mallet.src.Static;
using Mallet.src.Classes.Editor;
using System.Linq;

namespace Mallet.src.Classes.ObjectModels
{
	[GlobalClass]
	public partial class StormworksScene : Node3D
	{
		private bool InitializedTiles = false;
		public override void _Ready()
		{
			LoadTiles();
		}
		public void LoadTiles()
		{
			if (InitializedTiles)
			{
                //Todo: figure out a better error for this
				throw new NotImplementedException("Tiles already initialized.");
			}
            //check for duplicate references to same tile in the tile list (should never happen, but who knows)
            EditorState.LoadedTiles = EditorState.LoadedTiles.Distinct().ToList();

            // Load Tiles
     
            foreach (string tileFilename in EditorState.LoadedTiles)
            {
                //Todo: error handling
                StormworksTile NewTile = new(tileFilename,false);
                GD.Print(tileFilename);
                string path = ProjectResourceResolver.FilePathExistsInMod($"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles/{tileFilename}.xml");
                NewTile.LoadFromXML(path);
                NewTile.PositionByFilename();
                NewTile.InstanceOcean();
                AddChild(NewTile);
            }
            // Position them so they are center to the camera
            PositionContents();
			InitializedTiles = true;
        }
        private void PositionContents()
        {
            float minX = float.MaxValue, maxX = float.MinValue;
            float minZ = float.MaxValue, maxZ = float.MinValue;
            foreach (Node3D tile in GetChildren())
            {
                minX = Mathf.Min(tile.Position.X, minX);
                maxX = Mathf.Max(tile.Position.X, maxX);
                minZ = Mathf.Min(tile.Position.Z, minZ);
                maxZ = Mathf.Max(tile.Position.Z, maxZ);
            }
            Position = new Vector3(-(minX + maxX) / 2, 0, (minZ + maxZ) / 2);
        }
		public void Save()
		{
			string initialPath = Path.Join
			(
				EditorPreferences.StormworksAppDataDirectory,
				"data/mods",
				EditorState.ActiveProjectName,
				"/data/tiles"
			);
			foreach (Node potentialTile in GetChildren())
			{
				if (potentialTile is StormworksTile tile)
				{
                    XDocument serializedTile = tile.SerializeToXML();
                    
                    string intermediateTile = IntermediateTileXMLConverter.ToStormworksRepresentation(serializedTile);
                    File.WriteAllText(Path.Join(initialPath, tile.Name+".xml"), intermediateTile);
                    if (tile.HasTrees())
                    {
                        XDocument tileTrees = tile.Trees.SerializeToXML();
                        string intermediateTrees = IntermediateTileXMLConverter.ToStormworksRepresentation(tileTrees);
                        File.WriteAllText(Path.Join(initialPath, tile.Name + "_instances.xml"), intermediateTrees);
                    }
                }
			}
		}
	}
}
