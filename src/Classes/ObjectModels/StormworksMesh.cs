using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksMesh : MeshInstance3D, IStormworksLike, ISelectable
    {
        private TileCacheGlobal globalData;

        public event EventHandler LocalTransformChanged;
        public string FilePath { set; get; }
        public string ParentID { set; get; }
        public SeasonalFlagType SeasonalFlag { set; get; }
        public string ElementType { set; get; }
        public bool IsSelectable { get; set; } = true;
        public StormworksMesh()
        {
            SetNotifyLocalTransform(true);
            ElementType = "meshes";
        }
        public override void _Notification(int what)
        {
            if (what == NotificationLocalTransformChanged)
            {
                LocalTransformChanged?.Invoke(this,EventArgs.Empty);
            }
        }
        public XElement SerializeToXML()
        {
            return new XElement("mesh",
                new XAttribute("id",Name),
                ParentID != null? new XAttribute("parent_id",ParentID) : null,
                SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags",SeasonalFlag) : null,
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
        /// LoadFromXML should only be called after the StormworksMesh has entered the scene tree.
        /// </summary>
        /// <param name="meshXML"></param>
        public void LoadFromXML(XElement meshXML)
        {
            globalData = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
            ArgumentNullException.ThrowIfNull(meshXML, nameof(meshXML));

            XAttribute meshIdAttribute = meshXML.Attribute("id");
            Name = meshIdAttribute.Value;

            XAttribute pathAttribute = meshXML.Attribute("file_name");
            FilePath = pathAttribute.Value;

            XAttribute parent_id = meshXML.Attribute("parent_id");
            ParentID = parent_id?.Value ?? null;


            XAttribute seasonalFlagAttribute = meshXML.Attribute("seasonal_flags");
            SeasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);
  
            LoadMesh($"{globalData.SteamAppFilepath}/rom/{FilePath}");

            XElement transformElement = meshXML.Element("transform");
            Transform = StormworksTransformConverter.FromTransformElement(transformElement);
            CreateCollider();
        }
        public CollisionShape3D CreateCollider()
        {
            StaticBody3D StaticBody3D = new StaticBody3D();   
            CollisionShape3D MeshCollider = new CollisionShape3D();
            MeshCollider.Shape = Mesh.CreateTrimeshShape();
            AddChild(StaticBody3D);
            StaticBody3D.AddChild(MeshCollider);
            return MeshCollider;
        }
        public void GetPropertyTree(TreeItem specificRoot)
        {
            specificRoot.SetText(0,"Mesh");
        }
    }
    
}
