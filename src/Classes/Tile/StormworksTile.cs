using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.Resources;
using Mallet.src.Converters;
using Mallet.src.Extensions;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.Tile
{
	public partial class StormworksTile : StormworksTileBase
	{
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
			tile.LoadFromXML(document);
			tile.BuildColliders();
			tile.LoadTrees();
			return tile;
		}
		/// <inheritdoc cref="LoadFromXML(string)"/>
		public static Task<StormworksTile> LoadFromXMLAsync(string xmlPath)
		{
			return Task.Run(() => LoadFromXML(xmlPath));
		}
		/// <summary>
		/// Builds colliders for all IStormworksLike objects attached to the tile.
		/// </summary>
		public void BuildColliders()
		{
			foreach (Node node in this.RecursiveGetChildren())
			{
				if (node is ISelectable selectable)
				{
					selectable.BuildCollider();
				}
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
				treeQuality = (TreeQualityType) MalletProjectJSONManager.DeserializeJSON().TreeQuality;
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
	}
}