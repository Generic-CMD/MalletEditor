using System.IO;
using System.Linq;
using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksTile : StormworksLoadable
	{
		public StormworksTileTrees Trees { get; private set; }
		public string TileName { get; private set; }
		public StormworksTile(string tileName, bool isDemoTile) : base(tileName, isDemoTile)
		{
			TileName = tileName;
			Name = tileName;
		}
		public void BuildColliders()
		{
			foreach (ISelectable selectable in GetTree().GetNodesInGroup(SerializationIdentifier))
			{
				selectable.BuildCollider();
			}
		}
        public bool HasTrees()
		{
			return (Trees is not null && Trees.Multimesh.InstanceCount != 0);
		}
		public void LoadTrees()
		{
			if (Trees is not null)
			{
				throw new InvalidOperationException($"Attempted to load trees while they were already loaded for tile {TileName}");
			}
            string treeInstanceFileName = TileName + "_instances" + ".xml";
            string treeInstanceFilePath = ProjectResourceResolver.FilePathExistsInMod($"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles/{treeInstanceFileName}");
            string treeMeshPath = ProjectResourceResolver.FilePathExistsInMod($"{EditorPreferences.StormworksSteamDirectory}/rom/meshes/trees/fir_tree_lod_2.mesh");
            ArrayMesh treeMesh = StormworksMeshConverter.FromFile(treeMeshPath);
            StormworksTileTrees TileTrees = new(treeMesh);
            if (File.Exists(treeInstanceFilePath))
            {
                TileTrees.LoadFromXML(treeInstanceFilePath);
            }
            Trees = TileTrees;
            AddChild(TileTrees);
        }
		public void PositionByFilename()
		{
			int TileLocationBaseIndex; // will help to parse positions when placing tile (assuming there is no manual override)
			//Edgecase handling since the devs naming conventions are difficult to parse consistantly, if at all:
			if (TileName.Contains("volcanic"))
			{
				TileLocationBaseIndex = 1;
			}
			else
			{
				TileLocationBaseIndex = 2;
			}

			string[] TilePositionInfo = TileName.Split("_");
			Vector2 RelativeTileOffset;
			// doing this so that we can load tiles that exist in the dictionaries instead of being derived
			if (EditorState.TargetContinent == "arctic" || EditorState.TargetContinent == "island_33_tile")
			{
				var DerivedPositon = StormworksTilesPositions.DeriveRelativeTilePosition(TileName);
				RelativeTileOffset = new Vector2(DerivedPositon.X, -DerivedPositon.Y);
			}
			else if (EditorState.TargetContinent == "Misc")
			{
				var Children = GetParent().GetChildren();
				var OtherTiles = Children.OfType<Node3D>().ToList();

				var XMax = OtherTiles.Max(tile => tile.Position.X);
				var YMax = OtherTiles.Max(tile => tile.Position.Y);

				RelativeTileOffset = new Vector2(XMax/1000 + 1, YMax/1000 + 1);
			}
			else
			{
				RelativeTileOffset = new Vector2(float.Parse(TilePositionInfo?[TileLocationBaseIndex] ?? "0"), float.Parse(TilePositionInfo?[TileLocationBaseIndex + 1] ?? "0"));
			}
			Position = new Vector3(RelativeTileOffset.X * 1000, 0, RelativeTileOffset.Y * 1000);
		}
        public void InstanceOcean()
        {
            MeshInstance3D oceanMesh = new()
            {
                Mesh = new PlaneMesh()
                {
                    Size = new Vector2(1000, 1000)
                },
                MaterialOverride = GD.Load<StandardMaterial3D>("res://ocean.tres")
            };
            AddChild(oceanMesh);
        }
		public static XDocument CreateEmptyTileDefinition()
		{
			return new(
				new XDeclaration("1.0", "utf-8", "yes"),
				new XElement("definition",
					new XAttribute("is_island", true),
					new XAttribute("tile_type", 2),
					new XElement("meshes"),

					new XElement("physics_objects"),
					new XElement("physics_meshes"),
					new XElement("physics_dynamics"),

					new XElement("lights_omni"),
					new XElement("lights_spot"),
					new XElement("lights_tube"),

					new XElement("screens"),
					new XElement("edit_areas"),
					new XElement("interactables"),

					new XElement("door_logic_nodes"),
					new XElement("light_logic_nodes"),
					new XElement("rotation_logic_nodes"),
					new XElement("hanger_door_logic_nodes"),
					new XElement("audio_logic_nodes"),

					new XElement("tile_markers"),
					new XElement("mission_zones"),
					new XElement("dynamic_markers"),

					new XElement("ladders"),
					new XElement("perches"),
					new XElement("fires"),

					new XElement("train_tracks"),
					new XElement("volcano_markers"),
					new XElement("mineral_rocks")
				)
			);
		}
	}
}