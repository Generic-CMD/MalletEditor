using System.Collections.Generic;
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
            LoadFromXml(tileXML,IsVisualOnly,TileName,this);


			# region CreateOcean
            MeshInstance3D oceanMesh = new()
            {
                Mesh = new PlaneMesh()
                {
                    Size = new Vector2(1000, 1000)
                },
                MaterialOverride = GD.Load<StandardMaterial3D>("res://ocean.tres")
            };
            AddChild(oceanMesh);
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
					Transform3D localizedTransform = stormworksObject.GlobalTransform.LocalizeTransformPositionTo(GlobalTransform);
					XElement transformElement = StormworksTransformConverter.ToTransformElement(localizedTransform);
					stormworksObjectXML.Add(transformElement);
				}
				XElement rootForObject = definition.Element(stormworksObject.ElementType);
				rootForObject.Add(stormworksObjectXML);
			};
			return tileXml;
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
        public static void LoadFromXml(XDocument xmlDocument, bool isVisualOnly, string tileName, Node parent)
        {
            string path = ProjectResourceResolver.FilePathExistsInMod(
                $@"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles/{tileName}.xml"
            );

            var allPhysicsElements = xmlDocument.Descendants("physics_meshes").Elements("physics_mesh").ToList();

            XDocument tileXML = IntermediateTileXMLConverter.FromStormworksRepresentation(path);

            var allMeshElements = tileXML.Descendants("meshes").Elements("mesh");
            LoadMeshes(allMeshElements, parent, isVisualOnly, allPhysicsElements);

            LoadPhysics(allPhysicsElements, parent, isVisualOnly);

            var allOmniElements = tileXML.Descendants("lights_omni").Elements("light");
            LoadOmniLights(allOmniElements, parent);

            var allSpotElements = tileXML.Descendants("lights_spot").Elements("light");
            LoadSpotLights(allSpotElements, parent);

            var allInteractableElements = tileXML.Descendants("interactables").Elements("interactable");
            LoadInteractables(allInteractableElements, parent);

            var allEditAreas = tileXML.Descendants("edit_areas").Elements("edit_area");
            LoadEditAreas(allEditAreas, parent);
        }

        private static void LoadMeshes(IEnumerable<XElement> meshElements, Node parent, bool isVisualOnly, List<XElement> physicsElements)
        {
            foreach (XElement meshElement in meshElements)
            {
                StormworksMesh newMesh = new();
                newMesh.LoadFromXML(meshElement);
                parent.AddChild(newMesh);
                if (isVisualOnly) continue;

                newMesh.CreateCollider();
                foreach (XElement PhysElement in physicsElements)
                {
                    //TODO: PhysID not parsed from XML "id" tag?
                    string PhysID = Path.GetFileNameWithoutExtension(PhysElement.Attribute("file_name").Value);
                    string MeshPath = Path.GetFileNameWithoutExtension(newMesh.RomPath);
                    //TODO: PhysID==MeshPath+_phys?? Are ID and filename always coorelated??
                    if (PhysID == MeshPath || PhysID == MeshPath + "_phys" || CheckSyncedTransforms(meshElement, PhysElement))
                    {
                        StormworksPhys NewPhys = new()
                        {
                            Visible = false
                        };
                        newMesh.AddChild(NewPhys);
                        NewPhys.LoadFromXML(PhysElement);
                        NewPhys.AddToGroup(parent.Name);
                        GD.Print($"Matched Phys Object {PhysID} with Mesh Element {newMesh.Name}");
                        physicsElements.Remove(PhysElement);
                        break; //Should only have one phys match.
                    }
                }
            }
        }

        private static void LoadPhysics(IEnumerable<XElement> physElements, Node parent, bool isVisualOnly)
        {
            if (isVisualOnly) return;

            foreach (XElement physElement in physElements)
            {
                StormworksPhys newPhys = new();
                parent.AddChild(newPhys);
                newPhys.LoadFromXML(physElement);
                newPhys.AddToGroup(parent.Name);
            }
        }

        private static void LoadOmniLights(IEnumerable<XElement> omniElements, Node parent)
        {
            foreach (XElement omniElement in omniElements)
            {
                StormworksOmniLight newOmniLight = new();
                parent.AddChild(newOmniLight);
                newOmniLight.LoadFromXML(omniElement);
            }
        }

        private static void LoadSpotLights(IEnumerable<XElement> spotElements, Node parent)
        {
            foreach (XElement spotElement in spotElements)
            {
                StormworksSpotLight newSpotLight = new();
                parent.AddChild(newSpotLight);
                newSpotLight.LoadFromXML(spotElement);
            }
        }

        private static void LoadInteractables(IEnumerable<XElement> interactableElements, Node parent)
        {
            foreach (XElement interactableElement in interactableElements)
            {
                StormworksInteractable newInteractable = new();
                parent.AddChild(newInteractable);
                newInteractable.LoadFromXML(interactableElement);
            }
        }

        private static void LoadEditAreas(IEnumerable<XElement> editAreaElements, Node parent)
        {
            foreach (XElement editElement in editAreaElements)
            {
                StormworksEditArea newEdit = new();
                parent.AddChild(newEdit);
                newEdit.LoadFromXML(editElement);
            }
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




