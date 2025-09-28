using System.IO;
using System.Linq;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Extensions;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksTile : Node3D
	{
		public StormworksTileTrees Trees { get; private set; }
		//TODO: should probably make this node-tree based instead.
		public bool HasTrees { get
			{
				return Trees != null;
			}
		}
		public bool IsVisualOnly = false;
		public string TileName;
		public StormworksTile(string tileName, bool isVisualOnly = false)
		{
			Name = tileName;
			TileName = tileName;
			IsVisualOnly = isVisualOnly;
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
		public void PositionTileByFile()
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
		public void LoadFromXML()
		{
			string path = ProjectResourceResolver.FilePathExistsInMod($@"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles/{TileName}.xml");
			XDocument tileXML = IntermediateTileXMLConverter.FromStormworksRepresentation(path);
			#region Load Tile Meshes
			var allMeshElements = tileXML.Descendants("meshes").Elements("mesh");
			var prematurePhysicsElements = tileXML.Descendants("physics_meshes").Elements("physics_mesh");
			var allPhysicsElements = prematurePhysicsElements.ToList();
			foreach (XElement MeshElement in allMeshElements)
			{
				StormworksMesh NewMesh = new();
				AddChild(NewMesh);
				NewMesh.LoadFromXML(MeshElement);
				NewMesh.AddToGroup(Name);
				if (IsVisualOnly) continue;
				NewMesh.CreateCollider();
				foreach (XElement PhysElement in prematurePhysicsElements)
				{
					//TODO: PhysID not parsed from XML "id" tag?
					string PhysID = Path.GetFileNameWithoutExtension(PhysElement.Attribute("file_name").Value);
					string MeshPath = Path.GetFileNameWithoutExtension(NewMesh.RomPath);
					//TODO: PhysID==MeshPath+_phys?? Are ID and filename always coorelated??
					if (PhysID == MeshPath || PhysID == MeshPath + "_phys" || CheckSyncedTransforms(MeshElement, PhysElement))
					{
						StormworksPhys NewPhys = new()
						{
							Visible = false
						};
						NewMesh.AddChild(NewPhys);
						NewPhys.LoadFromXML(PhysElement);
						NewPhys.AddToGroup(Name);
						GD.Print($"Matched Phys Object {PhysID} with Mesh Element {NewMesh.Name}");
						allPhysicsElements.Remove(PhysElement);
						break; //Should only have one phys match.
					}
				}
			}
			#endregion
			//Create Ocean 1x1km
			MeshInstance3D OceanMesh = new()
			{
				Mesh = new PlaneMesh()
				{
					Size = new Vector2(1000, 1000)
				},
				MaterialOverride = GD.Load<StandardMaterial3D>("res://ocean.tres")
			};
			AddChild(OceanMesh);

			//TODO: Implement adding phys support (menu)
			#region Load Tile Phys
			if (!IsVisualOnly)
			{
				foreach (XElement PhysElement in allPhysicsElements)
				{
					StormworksPhys NewPhys = new();
					AddChild(NewPhys);
					NewPhys.LoadFromXML(PhysElement);
					NewPhys.AddToGroup(Name);
				}
			}
			#endregion

			#region Load Lights in Tile
			//Omni Lights
			var allOmniElements = tileXML.Descendants("lights_omni").Elements("light");
			foreach (XElement OmniElement in allOmniElements)
			{
				StormworksOmniLight NewOmniLight = new();
				AddChild(NewOmniLight);
				NewOmniLight.LoadFromXML(OmniElement);
			}
			//Spot Lights

			var allSpotElements = tileXML.Descendants("lights_spot").Elements("light");
			foreach (XElement SpotElement in allSpotElements)
			{
				StormworksSpotLight NewSpotLight = new();
				AddChild(NewSpotLight);
				NewSpotLight.LoadFromXML(SpotElement);

			}
			#endregion

			#region Load Tile Trees
			//TODO: ERROR HANDLING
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
            #endregion

            #region Load Interactables

            var allInteractableElements = tileXML.Descendants("interactables").Elements("interactable");
			foreach (XElement InteractableElement in allInteractableElements)
			{
				StormworksInteractable NewInteractable = new();
				AddChild(NewInteractable);
				NewInteractable.LoadFromXML(InteractableElement);
			}
			#endregion

			#region Load EditAreas

			var AllEditAreas = tileXML.Descendants("edit_areas").Elements("edit_area");
			foreach (XElement EditElement in AllEditAreas)
			{
				StormworksEditArea NewEdit = new();
				AddChild(NewEdit);
				NewEdit.LoadFromXML(EditElement);
			}
			#endregion
		}
		public XDocument SerializeToXML()
		{
			XDocument tileXml = CreateEmptyTileDefinition();
			XElement definition = tileXml.Element("definition");
			foreach (IStormworksLike stormworksObject in GetTree().GetNodesInGroup(Name))
			{
				XElement stormworksObjectXML = stormworksObject.SerializeToXML();
				if (stormworksObject.DefaultTransformSerialization)
				{
					//TODO: THIS ISNT WORKING AS IT SHOULD
					Transform3D localizedTransform = stormworksObject.GlobalTransform.LocalizeTransformPositionTo(GlobalTransform);
					XElement transformElement = StormworksTransformConverter.ToTransformElement(localizedTransform);
					stormworksObjectXML.Add(transformElement);
				}
				XElement rootForObject = definition.Element(stormworksObject.ElementType);
				rootForObject.Add(stormworksObjectXML);
			};
			return tileXml;
		}
		private static bool CheckSyncedTransforms(XElement MeshInstance, XElement PhysInstance)
		{
			Transform3D MeshTransform = StormworksTransformConverter.FromTransformElement(MeshInstance.Element("transform"));
			//GD.Print($"Mesh Transform {MeshTransform}");
			Transform3D PhysTransform = StormworksTransformConverter.FromTransformElement(PhysInstance.Element("transform"));
			//GD.Print($"Phys Transform {PhysTransform}");
			if (MeshTransform == PhysTransform)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
	}
}




