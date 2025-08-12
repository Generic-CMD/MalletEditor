using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Enum;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksPhys : MeshInstance3D, IStormworksLike, ISelectable
    {
        private TileCacheGlobal globalData;
        public StormworksPhys()
        {

        }
        public string ParentID { get; set; }
        public string ElementType { get; set; }
        public string FilePath { get; set; }
        public bool IsSelectable { get; set; } = false;
        public SeasonalFlagType SeasonalFlag { get; set; }

        public event EventHandler LocalTransformChanged;

        public override void _Ready()
        {
            ViewMenuHandler viewMenuHandler;
        
            ElementType = "physics_meshes";

            viewMenuHandler = GetNode<ViewMenuHandler>("/root/Root/CanvasLayer/EditorBar/HFlowContainer/MenuBar/View");


            viewMenuHandler.ShowPhysChanged += PhysViewChanged;
            


        }

        private void PhysViewChanged(object sender, ViewMenuEventArgs e)
        {
            if (e.ShowPhys)
            {
                Visible = true;
            }
            else
            {
                Visible = false;
            }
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
            throw new NotImplementedException();
        }
        public void HandleItemEdited(object editedItemObject, EventArgs _e)
        {

        }
        public void LoadPhys(string filepath)
        {
            ArgumentNullException.ThrowIfNull(filepath, nameof(filepath));
            Mesh = StormworksPhysConverter.FromFile(filepath);
        }
        public void LoadFromXML(XElement element)
        {
            globalData = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
            ArgumentNullException.ThrowIfNull(element, nameof(element));

            XAttribute meshIdAttribute = element.Attribute("id");
            Name = meshIdAttribute.Value;

            XAttribute pathAttribute = element.Attribute("file_name");
            FilePath = pathAttribute.Value;

            XAttribute parent_id = element.Attribute("parent_id");
            ParentID = parent_id?.Value ?? null;


            XAttribute seasonalFlagAttribute = element.Attribute("seasonal_flags");
            SeasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

            LoadPhys($"{globalData.SteamAppFilepath}/rom/{FilePath}");

            XElement transformElement = element.Element("transform");
            Transform = StormworksTransformConverter.FromTransformElement(transformElement);
            Visible = false;
        }

        public XElement SerializeToXML()
        {
            return new XElement("physics_mesh",
                new XAttribute("id", Name),
                ParentID != null ? new XAttribute("parent_id", ParentID) : null,
                SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", SeasonalFlag) : null,
                new XAttribute("file_name", FilePath),
                StormworksTransformConverter.ToTransformElement(this)
            );
        }
    }
}
