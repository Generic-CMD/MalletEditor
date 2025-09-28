using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Classes.PropertyMenu.Extensions;

namespace Mallet.src.Classes.ObjectModels
{
    internal partial class EditAreaRepresentative : BoxMesh
    {
        internal EditAreaRepresentative()
        {
            Size = new Vector3(1, 1, 1);
            Material = GD.Load<StandardMaterial3D>(@"res://EditorMaterials/EditMaterial.tres");
     
        }
    }
    public partial class StormworksEditArea : MeshInstance3D, IStormworksLike, ISelectable
    {
        public string ID { get; set; }
        public int GridSize { set; get; }
        public bool IsStatic { set; get; }
        public string ParentID { set; get; }
        public string ElementType { get; } = "edit_areas";
        public bool DefaultTransformSerialization { get; } = true;
        public SeasonalFlagType SeasonalFlag { set; get; }
        public string DefaultVehicle {  set; get; }
        public bool  IsInvisibleVehicle { set; get; }
        public bool IsSelectable { get; set; }
        public event EventHandler LocalTransformChanged;
        public override void _Ready()
        {
            AddToGroup(ElementType);
        }
        public CollisionShape3D CreateCollider()
        {
            StaticBody3D MeshStat = new();
            CollisionShape3D Collider = new();
            Collider.Shape = new EditAreaRepresentative().CreateTrimeshShape();
            MeshStat.AddChild(Collider);
            AddChild(MeshStat);
            return Collider;
        }
        public void CreateInteractableRepresenative()
        {
            Mesh = new EditAreaRepresentative();
        }
        public void PlaceEditArea(XElement transform, XElement size)
        {
            Transform = StormworksTransformConverter.FromTransformElement(transform);
            Scale = new Vector3(float.Parse(size.Attribute("x")?.Value ?? "0"), float.Parse(size.Attribute("y")?.Value ?? "0"), float.Parse(size.Attribute("z")?.Value ?? "0"));
        }
        public void LoadFromXML(XElement element)
        {
            ID = element.Attribute("id")?.Value ?? "editarea";
            Name = ID;
            ParentID = element.Attribute("parent_id")?.Value ?? null;
            SeasonalFlag = (SeasonalFlagType)int.Parse(element.Attribute("seasonal_flags")?.Value ?? "0");
            GridSize = int.Parse(element.Attribute("grid_size")?.Value ?? "0");
            IsStatic = bool.Parse(element.Attribute("is_static")?.Value ?? "false");
            DefaultVehicle = element.Attribute("default_vehicle")?.Value ?? null;
            IsInvisibleVehicle = bool.Parse(element.Attribute("is_invisible_vehicle")?.Value ?? "false");

            var transform = element.Element("transform");
            var size = element.Element("size");

            PlaceEditArea(transform,size);
            CreateCollider();
            CreateInteractableRepresenative();
        }
        public XElement SerializeToXML()
        {
            return new XElement("edit_area",
                new XAttribute("id", Name),
                ParentID != null ? new XAttribute("parent_id", ParentID) : null,
                SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)SeasonalFlag) : null,
                GridSize != 0 ? new XAttribute("grid_size", GridSize) : null,
                IsStatic != false ? new XAttribute("is_static", IsStatic) : null,
                DefaultVehicle != null ? new XAttribute("default_vehicle", DefaultVehicle) : null,
                IsInvisibleVehicle != false ? new XAttribute("is_invisible_vehicle", IsInvisibleVehicle) : null
            );
        }
        public IPropertyMenuExtension GetMenuExtension()
        {
            return new EditAreaPropertyExtension(this);
        }
    }
}
