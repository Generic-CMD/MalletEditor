using System.IO;
using System.Linq;
using System.Xml.Linq;
using Mallet.src.Converters;
using Mallet.src.Extensions;
using Mallet.src.Classes.ObjectModels;
using Godot;
using System.Security.Cryptography.X509Certificates;
using Mallet.src.Enum;

namespace Mallet.src.Abstract
{
	/// <summary>
	/// An Abstract class used to represent a tile-like object which is loaded from XML.
	/// Primarily used for MalletAsset and StormworksTile.
	/// </summary>
    public abstract partial class StormworksLoadable : Node3D
    {
		/// <summary>
		/// Used to identify objects that are to be serialized with this loadable.
		/// </summary>
        public string SerializationIdentifier { get; protected set; }
		/// <summary>
		/// Ignore loading physics (Used for demo tiles)
		/// </summary>
        public bool IgnorePhysics { get; protected set; }
		/// <summary>
		/// Creates a new StormworksLoadable
		/// </summary>
		/// <param name="serializationIdentifier"></param>
		/// <param name="ignorePhysics"></param>
		public StormworksLoadable(string serializationIdentifier, bool ignorePhysics) 
		{
			SerializationIdentifier = serializationIdentifier;
			IgnorePhysics = ignorePhysics;
		}
		private void SetSerializationData<T>(T obj) where T:
			Node3D,
			IStormworksLike
		{
			obj.AddToGroup(SerializationIdentifier);
			obj.LoadableContainer = this;
		}
		/// <summary>
		/// Parents the IStormworksLike object to this StormworksLoadable. Sets the appropriate Serializationidentifier and LoadableContainer on the object.
		/// This should be used instead of Node3D.AddChild() when parenting IStormworksLike Nodes.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="obj"></param>
		public void AddStormworksObject<T>(T obj) where T: 
			Node3D, 
			IStormworksLike
		{
			SetSerializationData(obj);
			AddChild(obj);
		}
        public T InstansiateObjectFromXML<T>(XElement xml) where T : 
			Node3D, 
			IStormworksLike,
			IStormworksLoadable<T>
        {
			var obj = T.LoadFromXML(xml);

			obj.AddToGroup(obj.ElementType);
			obj.AddToGroup(obj.SeasonalFlag.ToString());
			if (obj.SeasonalFlag != SeasonalFlagType.None) { obj.Visible = false; };
			AddStormworksObject(obj);
            return obj;
        }
        public void LoadFromXML(string xmlPath)
        {
            XDocument xml = IntermediateTileXMLConverter.FromStormworksRepresentation(xmlPath);
            LoadFromXML(xml);
        }
        public void LoadFromXML(XDocument tileXML)
        {

            //TODO: This can probably be done better but for now it works.
            var allMeshElements = tileXML.Descendants("meshes").Elements("mesh");
            var allPhysicsElements = tileXML.Descendants("physics_meshes").Elements("physics_mesh").ToList();
            foreach (XElement meshElement in allMeshElements)
            {
                var mesh = InstansiateObjectFromXML<StormworksMesh>(meshElement);
                if (IgnorePhysics) continue;
                foreach (XElement physicsElement in allPhysicsElements)
                {
                    //Attach phys if it matches
                    string PhysID = Path.GetFileNameWithoutExtension(physicsElement.Attribute("file_name").Value);
                    string MeshPath = Path.GetFileNameWithoutExtension(mesh.RomPath);
                    if (!(PhysID == MeshPath || PhysID == MeshPath + "_phys" || CheckSyncedTransforms(meshElement, physicsElement))) continue;
					var phys = StormworksPhys.LoadFromXML(physicsElement);
					SetSerializationData(phys);
					//clear it's transform since its parented
					phys.Transform = Transform3D.Identity;
					mesh.AddChild(phys);
                    allPhysicsElements.Remove(physicsElement);
                    //can only find one match
                    break;
                }
            }
            if (!IgnorePhysics)
            {
                foreach (XElement element in allPhysicsElements)
                {
                    InstansiateObjectFromXML<StormworksPhys>(element);
                }
            }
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
		public XDocument SerializeToXML()
        {
            XDocument tileXml = StormworksTile.CreateEmptyTileDefinition();
            XElement definition = tileXml.Element("definition");
            foreach (IStormworksLike stormworksObject in GetTree().GetNodesInGroup(SerializationIdentifier))
            {
                XElement stormworksObjectXML = stormworksObject.SerializeToXML();
                if (stormworksObject.DefaultTransformSerialization)
                {
                    Transform3D localizedTransform = stormworksObject.GlobalTransform.LocalizeTransformPositionTo(GlobalTransform);
                    XElement transformElement = StormworksTransformConverter.ToTransformElement(localizedTransform);
                    stormworksObjectXML.Add(transformElement);
                }
				//Serialize default attributes
				stormworksObjectXML.Add(
					stormworksObject.Id != null ? new XAttribute("id", stormworksObject.Id): null,
					stormworksObject.ParentId != null ? new XAttribute("parent_id", stormworksObject.ParentId): null,
					stormworksObject.SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)stormworksObject.SeasonalFlag) : null
				);
                XElement rootForObject = definition.Element(stormworksObject.ElementType);
                rootForObject.Add(stormworksObjectXML);

				////tag if in asset
				//if (stormworksObject)
            };
            return tileXml;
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
