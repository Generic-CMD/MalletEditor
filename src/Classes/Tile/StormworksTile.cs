using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Resources;
using Mallet.src.Converters;
using Mallet.src.Exceptions.Tile;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.Tile
{
	public partial class StormworksTile : StormworksTileBase, ISelectable
	{
		#region ISelectable Implementation
		public bool Scalable { get; set; } = true;
		public bool Locked { get; set; } = true;
		public bool Selectable { get; set; } = false;

		public event EventHandler LocalTransformChanged;
		#endregion

		#region Tile Properties
		public bool IsIsland { get; set; }
		public int TileType { get; set; }
		public bool IsPurchaseable { get; set; }
		public int PurchaseCost { get; set; }
		public int SeaFloorHeight { get; set; }
		#endregion
		private static readonly Dictionary<int?, string> TreeQualityStrings = new Dictionary<int?, string>()
		{
			[0] = "meshes/trees/fir_tree_lod_2.mesh",
			[1] = "meshes/trees/fir_tree_lod_1.mesh",
			[2] = "meshes/trees/fir_tree.mesh"
		};
		public StormworksTileTrees Trees { get; private set; }
		public string TileName { get; private set; }
		/// <summary>
		/// Private constructor, instance with static method.
		/// </summary>
		/// <param name="tileName"></param>
		private StormworksTile(string tileName) : base(tileName)
		{
			TileName = tileName;
			Name = tileName;
		}
		/// <summary>
		/// Loads the tile given the path.
		/// </summary>
		/// <param name="xmlPath">The path to the XML to be loaded. The base of the path will be used as the name of the tile.</param>
		/// <remarks>
		/// TileName is set to the base of the path without the extension
		/// </remarks>
		/// <returns><see cref="StormworksTile"/></returns>
		public static StormworksTile LoadFromXML(string xmlPath)
		{
			var document = IntermediateTileXMLConverter.FromStormworksRepresentation(xmlPath);
			var tileName = Path.GetFileNameWithoutExtension(xmlPath);
			GD.Print($"Resolved tile name is {tileName}");
			var tile = new StormworksTile(tileName);

			var tileProperties = document.Element("definition");
			tile.IsIsland = bool.Parse(tileProperties.Attribute("is_island")?.Value ?? "false");
			tile.TileType = int.Parse(tileProperties.Attribute("tile_type")?.Value ?? "0");
			tile.IsPurchaseable = bool.Parse(tileProperties.Attribute("is_purchaseable")?.Value ?? "false");
			tile.PurchaseCost = int.Parse(tileProperties.Attribute("purchase_cost")?.Value ?? "0");
			tile.SeaFloorHeight = int.Parse(tileProperties.Attribute("sea_floor_height")?.Value ?? "0");

			tile.LoadFromXML(document);
			tile.LoadTrees();
			tile.BuildCollider();
			return tile;
		}
		public override XDocument SerializeToXML()
		{
			XDocument doc = base.SerializeToXML();
			var definition = doc.Element("definition");
			definition.Add(
				IsIsland != false ? new XAttribute("is_island", true) : null,
				TileType != 0 ? new XAttribute("tile_type", TileType) : null,
				IsPurchaseable != false ? new XAttribute("is_purchaseable", IsPurchaseable) : null,
				PurchaseCost != 0 ? new XAttribute("purchase_cost", PurchaseCost) : null,
				SeaFloorHeight != 0 ? new XAttribute("sea_floor_height", SeaFloorHeight) : null
			);
			return doc;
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
			return Trees is not null && Trees.Multimesh.InstanceCount != 0;
		}
		private void LoadTrees()
		{
			if (Trees is not null)
			{
				throw new InvalidOperationException($"Attempted to load trees while they were already loaded for tile {TileName}");
			}
			TreeQualityType treeQuality;
			if (EditorState.ActiveProjectName != string.Empty) //this occurs on the start menu, so we'll just assume a medium quality
			{
				treeQuality = (TreeQualityType)MalletProjectJSONManager.DeserializeJSON().TreeQuality;
			}
			else
			{
				treeQuality = TreeQualityType.Medium;
			}
			string treeInstanceFileName = TileName + "_instances" + ".xml";
			string treeInstanceFilePath = ProjectResourceResolver.ResolveGlobalPath($"data/tiles/{treeInstanceFileName}");

			string treeMeshPath = ProjectResourceResolver.ResolveGlobalPath(TreeQualityStrings[(int)treeQuality]);
			ArrayMesh treeMesh = StormworksResourceServer.GetMesh(treeMeshPath);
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

				RelativeTileOffset = new Vector2(XMax / 1000 + 1, YMax / 1000 + 1);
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
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup()
			{
				new StormworksTilePropertyExtension(this)
			};

		}
		/// <summary>
		/// Returns tile collider as StaticBody3D, or null if nothing found
		/// </summary>
		///<returns>StaticBody3D | Null</returns>
		public CollisionShape3D GetCollider()
		{
			foreach (var child in GetChildren())
			{
				if (child.Name == "TileCollider")
				{
					var collider = child.GetChild(0); //will always be the collisionshape
					return (CollisionShape3D)collider;
				}
			}
			return null;
		}
		public CollisionShape3D BuildCollider()
		{
			var shape = new BoxShape3D()
			{
				Size = new Vector3(1000, 500, 1000)
			};
			var collider = new CollisionShape3D()
			{
				Shape = shape
			};
			var body = new StaticBody3D();
			AddChild(body);
			body.AddChild(collider);
			collider.Disabled = true;
			body.Name = "TileCollider";

			return collider;
		}
	}
}