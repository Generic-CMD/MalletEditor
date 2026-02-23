using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Exceptions.Tile;
using Mallet.src.Extensions;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.Tile
{
	/// <summary>
	/// An Abstract class used to represent a tile-like object which is loaded from XML.
	/// Primarily used for MalletAsset and StormworksTile.
	/// </summary>
	public abstract partial class StormworksTileBase : Node3D
	{
		/// <summary>
		/// Used to identify objects that are to be serialized with this tile.
		/// </summary>
		public string SerializationIdentifier { get; protected set; }
		Dictionary<int, List<IStormworksLike>> AssetGroups = new Dictionary<int, List<IStormworksLike>>();
		/// <summary>
		/// Creates a new tile
		/// </summary>
		/// <param name="serializationIdentifier"></param>
		internal StormworksTileBase(string serializationIdentifier)  
		{
			SerializationIdentifier = serializationIdentifier;
		}
		public int AssetInstanceCounter;
		/// <summary>
		/// Parents the IStormworksLike object to this tile. Sets the appropriate SerializationIdentifier and LoadableContainer on the object.
		/// This should be used instead of Node3D.AddChild() when parenting IStormworksLike Nodes.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="obj"></param>
		public void AddStormworksObject(IStormworksLike obj)
		{
			SetSerializationData(obj);
			AddChild((Node)obj);
		}
		private void AssignDefaultValues(XElement xml, IStormworksLike obj) //TODO: make this work for ID and parentID too
		{
			obj.Id = xml.Attribute("id")?.Value;
			obj.ParentId = xml.Attribute("parent_id")?.Value;
			obj.SeasonalFlag = SeasonalTypeParser.FromXMLValueString(xml.Attribute("seasonal_flags")?.Value);
			obj.AssetId = int.Parse(xml.Attribute("m_asset_id")?.Value ?? "0");
			if (obj.AssetId != 0)
			{
				AddToAssetGroup(obj);
			}
		}
        public T InstansiateObjectFromXML<T>(XElement xml) where T : 
			Node3D, 
			IStormworksLike,
			IStormworksLoadable<T>
        {
			var obj = T.LoadFromXML(xml);
			AssignDefaultValues(xml,obj); //this isnt pretty but will do
			obj.AddToGroup(obj.SeasonalFlag.ToString());
			if (obj.SeasonalFlag != SeasonalFlagType.None) { obj.Visible = false; };
			AssetInstanceCounter = Mathf.Max(AssetInstanceCounter, obj.AssetId); 
			AddStormworksObject(obj);
            return obj;
        }
		private void AddToAssetGroup(IStormworksLike obj)
		{
			if (!AssetGroups.ContainsKey(obj.AssetId))
				AssetGroups[obj.AssetId] = new List<IStormworksLike>();
			AssetGroups[obj.AssetId].Add(obj);
		}
		private void SetSerializationData(IStormworksLike obj) 
		{
			obj.AddToGroup(SerializationIdentifier);
			obj.AddToGroup(obj.ElementType);
			obj.SetNotifyLocalTransform(true);
			obj.TileContainer = this;
		}
		/// <summary>
		/// Loads the tile from an XDocument.
		/// </summary>
		/// <exception cref=""></exception>
		/// <param name="tileXML"></param>
        internal void LoadFromXML(XDocument tileXML)
        {
            var allMeshElements = tileXML.Descendants("meshes").Elements("mesh");
            var allPhysicsElements = tileXML.Descendants("physics_meshes").Elements("physics_mesh").ToList();
            foreach (XElement meshElement in allMeshElements)
            {
				var mesh = InstansiateObjectFromXML<StormworksMesh>(meshElement);
                foreach (XElement physicsElement in allPhysicsElements)
                {
                    string PhysID = Path.GetFileNameWithoutExtension(physicsElement.Attribute("file_name").Value);
                    string MeshPath = Path.GetFileNameWithoutExtension(mesh.RomPath);
                    if (!(PhysID == MeshPath || PhysID == MeshPath + "_phys" || CheckSyncedTransforms(meshElement, physicsElement))) continue;
					var phys = InstansiateObjectFromXML<StormworksPhys>(physicsElement);
					//clear it's transform since its parented
					phys.Transform = Transform3D.Identity;
					RemoveChild(phys);
					mesh.AddChild(phys);
                    allPhysicsElements.Remove(physicsElement);
                    //can only find one match
                    break;
                }
            }
            foreach (XElement element in allPhysicsElements)
            {
                InstansiateObjectFromXML<StormworksPhys>(element);
            }
			// Generic Elements that don't require special treatment
			var allSpotElements = tileXML.Descendants("lights_spot").Elements("light");
			foreach (XElement element in allSpotElements)
			{
				InstansiateObjectFromXML<StormworksSpotLight>(element);
			}

			var allOmniElements = tileXML.Descendants("lights_omni").Elements("light");
			foreach (XElement element in allOmniElements)
			{
				InstansiateObjectFromXML<StormworksOmniLight>(element);
			}

			var allTubeElements = tileXML.Descendants("lights_tube").Elements("light");
			foreach (XElement element in allTubeElements)
			{
				InstansiateObjectFromXML<StormworksTubeLight>(element);
			}

			var allEditAreas = tileXML.Descendants("edit_areas").Elements("edit_area");
			foreach (XElement element in allEditAreas)
			{
				InstansiateObjectFromXML<StormworksEditArea>(element);
			}

			var interactables = tileXML.Descendants("interactables").Elements("interactable");
			foreach (XElement element in interactables)
			{
				InstansiateObjectFromXML<StormworksInteractable>(element);
			}

			var fires = tileXML.Descendants("fires").Elements("fire");
			foreach (XElement element in fires)
			{
				InstansiateObjectFromXML<StormworksFire>(element);
			}

			var ladders = tileXML.Descendants("ladders").Elements("ladder");
			foreach (XElement element in ladders)
			{
				InstansiateObjectFromXML<StormworksLadder>(element);
			}

			var tracks = tileXML.Descendants("train_tracks").Elements("track");
			foreach (XElement element in tracks)
			{
				InstansiateObjectFromXML<StormworksTrain>(element);
			}

			var minerals = tileXML.Descendants("mineral_rocks").Elements("rock");
			foreach (XElement element in minerals)
			{
				InstansiateObjectFromXML<StormworksMineral>(element);
			}

			var dynamicmarkers = tileXML.Descendants("dynamic_markers").Elements("dynamic_marker");
			foreach (XElement element in dynamicmarkers)
			{
				InstansiateObjectFromXML<StormworksDynamicMarker>(element);
			}

			var perches = tileXML.Descendants("perches").Elements("perch");
			foreach (XElement element in perches)
			{
				InstansiateObjectFromXML<StormworksPerch>(element);
			}

			var rotationlogic = tileXML.Descendants("rotation_logic_nodes").Elements("logic");
			foreach (XElement element in rotationlogic)
			{
				InstansiateObjectFromXML<StormworksRotationLogic>(element);
			}

			var lightlogic = tileXML.Descendants("light_logic_nodes").Elements("logic");
			foreach (XElement element in lightlogic)
			{
				InstansiateObjectFromXML<StormworksLightLogic>(element);
			}

			var doorlogic = tileXML.Descendants("door_logic_nodes").Elements("logic");
			foreach (XElement element in doorlogic)
			{
				InstansiateObjectFromXML<StormworksDoorLogic>(element);
			}

			var hangerlogic = tileXML.Descendants("hangar_door_logic_nodes").Elements("logic");
			foreach (XElement element in hangerlogic)
			{
				InstansiateObjectFromXML<StormworksHangarDoorLogic>(element);
			}

			var audiologic = tileXML.Descendants("audio_logic_nodes").Elements("logic");
			foreach (XElement element in audiologic)
			{
				InstansiateObjectFromXML<StormworksAudioLogic>(element);
			}

			var tilemarkers = tileXML.Descendants("tile_markers").Elements("markers");
			foreach (XElement element in tilemarkers)
			{
				InstansiateObjectFromXML<StormworksTileMarker>(element);
			}

			var missionzones = tileXML.Descendants("mission_zones").Elements("zone");
			foreach (XElement element in missionzones)
			{
				InstansiateObjectFromXML<StormworksMissionZone>(element);
			}

			var volcanoMarkers = tileXML.Descendants("volcano_markers").Elements("volcano");
			foreach (XElement element in volcanoMarkers)
			{
				InstansiateObjectFromXML<StormworksVolcanoMarker>(element);
			}

		}
		public void ReconstructAssets()
		{ 
			foreach (var (assetId, group) in AssetGroups)
			{
				AssetInstanceCounter++;
				var asset = MalletAsset.FromExistingObjects(group, string.Empty, this);
				
				asset.BuildCollider();
			}
		}
		private void SerializeObjectTransform(XElement objectRoot, IStormworksLike stormworksObject)
		{
			Transform3D localizedTransform = stormworksObject.GlobalTransform.LocalizeTransformPositionTo(GlobalTransform);
			if (localizedTransform == Transform3D.Identity) return;
			XElement transformElement = StormworksTransformConverter.ToTransformElement(localizedTransform);
			objectRoot.Add(transformElement);
		}
		public XDocument SerializeToXML()
        {
			XDocument tileXml = CreateEmptyTileDefinition();
            XElement definition = tileXml.Element("definition");
            foreach (IStormworksLike stormworksObject in GetTree().GetNodesInGroup(SerializationIdentifier))
            {
                XElement stormworksObjectXML = stormworksObject.SerializeToXML();
                if (stormworksObject.DefaultTransformSerialization)
                {
					SerializeObjectTransform(stormworksObjectXML, stormworksObject);
                }
				//Serialize default attributes
				stormworksObjectXML.Add(
					stormworksObject.Id != null ? new XAttribute("id", stormworksObject.Id): null,
					stormworksObject.ParentId != null ? new XAttribute("parent_id", stormworksObject.ParentId): null,
					stormworksObject.SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)stormworksObject.SeasonalFlag) : null,
					stormworksObject.AssetId != 0 ? new XAttribute("m_asset_id",stormworksObject.AssetId) : null
				);
                XElement rootForObject = definition.Element(stormworksObject.ElementType);
				if (rootForObject is null)
				{
					throw new TileSerializationException($"ElementType \"{stormworksObject.ElementType}\" is not valid!");
				}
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
					new XElement("hangar_door_logic_nodes"),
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
		private static bool CheckSyncedTransforms(XElement MeshInstance, XElement PhysInstance)
        {
            Transform3D MeshTransform = StormworksTransformConverter.FromTransformElement(MeshInstance.Element("transform"));
            Transform3D PhysTransform = StormworksTransformConverter.FromTransformElement(PhysInstance.Element("transform"));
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
