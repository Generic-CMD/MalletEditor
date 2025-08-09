using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksMesh : MeshInstance3d, IStormworksSerializable, IStormworksLoadable, IPropertyMenu
    {
        private TileCacheGlobal globalData;
        public string FilePath { set; get; }
        public string ParentID { set; get; }
        public string SeasonalFlag { set; get; }
        public string ElementType { set; get; }
        public StormworksMesh()
        {
            SetNotifyLocalTransform(true);
            ElementType = "meshes";

        }
        public override void _Ready() {

            globalData = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        }
        public XElement SerializeToXML()
        {
            return new XElement("mesh",
                new XAttribute("id",Name),
                ParentID != null ? new XAttribute("parent_id",ParentID) : null,
                SeasonalFlag != null ? new XAttribute("seasonal_flags",SeasonalFlag) : null,
                new XAttribute("file_name", FilePath),
                StormworksTransformConverter.ToTransformElement(this)
            );
        }
        public void LoadMesh(string filePath)
        {
            ArgumentNullException.ThrowIfNull(filePath, nameof(filePath));
            Mesh = StormworksMeshConverter.FromFile(filePath);
        }
        /// <summary>
        /// Loads a StormworksMesh from the <Mesh> xml element.
        /// This involves a lot of IO, particularly with the mesh loading, so it should be called from a thread.
        /// </summary>
        /// <param name="meshXML"></param>
        public void LoadFromXML(XElement meshXML)
        {
            ArgumentNullException.ThrowIfNull(meshXML, nameof(meshXML));

            XAttribute meshIdAttribute = meshXML.Attribute("id");
            Name = meshIdAttribute.Value;

            XAttribute pathAttribute = meshXML.Attribute("file_name");
            FilePath = pathAttribute.Value;

            XAttribute parent_id = meshXML.Attribute("parent_id");
            ParentID = parent_id?.Value ?? null;

            XAttribute seasonalFlagAttribute = meshXML.Attribute("seasonal_flags");
            SeasonalFlag = seasonalFlagAttribute?.Value ?? null;
  
            LoadMesh($"{globalData.SteamAppFilepath}/rom/{FilePath}");

            XElement transformElement = meshXML.Element("transform");
            Transform = StormworksTransformConverter.FromTransformElement(transformElement);
        }
        public void GenerateColliderFromMesh()
        {
            CollisionShape3D MeshCollider = new CollisionShape3D();
            MeshCollider.Shape = Mesh.CreateTrimeshShape();
            AddChild(MeshCollider);
        }

        public Tree GetPropertyTree()
        {
            Tree tree = new Tree();
            var root = tree.CreateItem();
            root.SetText(0,$"{Name}");

            var transformElement = root.CreateChild();
            transformElement.SetText(0,"Transform");
            
            var positionElement = transformElement.CreateChild();
            positionElement.SetText(0, "Position");
            
            String[] componentElementNames = ["X","Y","Z"];

            foreach (string componentElementName in componentElementNames)
            {
                var componentElement = transformElement.CreateChild();
                componentElement.SetText(0, componentElementName);
                componentElement.SetEditable(1, true);
            }
            return tree;
        }
    }
    
}
