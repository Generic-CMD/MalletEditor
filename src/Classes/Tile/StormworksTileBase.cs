using System.IO;
using System.Linq;
using System.Xml.Linq;
using Mallet.src.Converters;
using Mallet.src.Extensions;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using Mallet.src.Abstract;
using Godot;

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
		/// <summary>
		/// Creates a new tile
		/// </summary>
		/// <param name="serializationIdentifier"></param>
		/// <param name="ignorePhysics"></param>
		internal StormworksTileBase(string serializationIdentifier) 
		{
			SerializationIdentifier = serializationIdentifier;
		}
		/// <summary>
		/// Parents the IStormworksLike object to this tile. Sets the appropriate Serializationidentifier and LoadableContainer on the object.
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
        private T InstansiateObjectFromXML<T>(XElement xml) where T : 
			Node3D, 
			IStormworksLike,
			IStormworksLoadable<T>
        {
			var obj = T.LoadFromXML(xml);
			AddStormworksObject(obj);
            return obj;
        }
		private void SetSerializationData<T>(T obj) where T :
			Node3D,
			IStormworksLike
		{
			obj.AddToGroup(SerializationIdentifier);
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
					var phys = StormworksPhys.LoadFromXML(physicsElement);
					//clear it's transform since its parented
					phys.Transform = Transform3D.Identity;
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
		}
		private void SerializeObjectTransform(XElement objectRoot, IStormworksLike stormworksObject)
		{
			Transform3D localizedTransform = stormworksObject.GlobalTransform.LocalizeTransformPositionTo(GlobalTransform);
			if (localizedTransform == Transform3D.Identity) return;
			XElement transformElement = StormworksTransformConverter.ToTransformElement(localizedTransform);
			objectRoot.Add(transformElement);
		}
        public virtual XDocument SerializeToXML()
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
					stormworksObject.SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)stormworksObject.SeasonalFlag) : null
				);
                XElement rootForObject = definition.Element(stormworksObject.ElementType);
				if (rootForObject is null)
				{
					//Erm... this should never happen but if something isn't defined correctly...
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
