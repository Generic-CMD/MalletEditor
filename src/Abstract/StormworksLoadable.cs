using System.IO;
using System.Linq;
using System.Xml.Linq;
using Mallet.src.Converters;
using Mallet.src.Extensions;
using Mallet.src.Classes.ObjectModels;
using Godot;

namespace Mallet.src.Abstract
{
    //Base class to represent any class that can be loaded from a stormworks tile-like XML.
    //used for assets and tiles.
    //TODO: maybe there is a better name for this?
    public abstract partial class StormworksLoadable : Node3D
    {
        public string SerializationIdentifier { get; protected set; }
        public bool IgnorePhysics { get; protected set; }
        public virtual T InstansiateObject<T>() where T : Node3D, IStormworksLike, new()
        {
            var obj = new T();
            //For serialization
            obj.AddToGroup(SerializationIdentifier);
            //For highlighting functionality
            obj.AddToGroup(obj.ElementType);
            obj.SetNotifyLocalTransform(true);
			obj.LoadableContainer = this;
            AddChild(obj);
            return obj;
        }
        public T InstansiateObjectFromXML<T>(XElement xml) where T : Node3D, IStormworksLike, new()
        {
            var obj = InstansiateObject<T>();
            obj.LoadFromXML(xml);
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
                    var phys = InstansiateObjectFromXML<StormworksPhys>(physicsElement);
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
                XElement rootForObject = definition.Element(stormworksObject.ElementType);
                rootForObject.Add(stormworksObjectXML);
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
