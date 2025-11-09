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
        internal EditAreaRepresentative(Vector3 ProvidedSize)
        {
            Size = ProvidedSize;
            Material = GD.Load<StandardMaterial3D>(@"res://src//EditorMaterials/EditMaterial.tres");
        }
    }
    public partial class StormworksEditArea : 
		MeshInstance3D,
		IStormworksLike<StormworksEditArea>, 
		ISelectable
    {
        public string Id { get; set; }
        public int GridSize { set; get; }
        public bool IsStatic { set; get; }
        public string ParentId { set; get; }
        public string ElementType { get; } = "edit_areas";
        public StormworksLoadable LoadableContainer { get; set; } 
        public bool DefaultTransformSerialization { get; } = true;
        public SeasonalFlagType SeasonalFlag { set; get; }
        public string DefaultVehicle {  set; get; }
        public bool  IsInvisibleVehicle { set; get; }
        public bool IsSelectable { get; set; }
        public event EventHandler LocalTransformChanged;
		public StormworksEditArea()
		{

		}
        public override void _Ready()
        {
            AddToGroup(ElementType);
        }
        public CollisionShape3D BuildCollider()
        {
            StaticBody3D MeshStat = new();
            CollisionShape3D Collider = new();
            Collider.Shape = Mesh.CreateTrimeshShape();
            MeshStat.AddChild(Collider);
            AddChild(MeshStat);
            return Collider;
        }
        public void CreateInteractableRepresenative(Vector3 Size)
        {
            Mesh = new EditAreaRepresentative(Size);
        }
        public Vector3 PlaceEditArea(XElement transform, XElement size)
        {
            Transform = StormworksTransformConverter.FromTransformElement(transform);
            return new Vector3(float.Parse(size.Attribute("x")?.Value ?? "0"), float.Parse(size.Attribute("y")?.Value ?? "0"), float.Parse(size.Attribute("z")?.Value ?? "0"));
        }
		public StormworksEditArea LoadFromXML(XElement xml)
		{
			var idElement = xml.Attribute("id") ?? throw new NotImplementedException("uh oh");
			string id = idElement.Value;
			throw new NotImplementedException();
		}
        public void LoadFromXML(XElement element)
        {
            Id = element.Attribute("id")?.Value ?? "editarea";
            Name = Id;
            ParentId = element.Attribute("parent_id")?.Value ?? null;
            SeasonalFlag = (SeasonalFlagType)int.Parse(element.Attribute("seasonal_flags")?.Value ?? "0");
            GridSize = int.Parse(element.Attribute("grid_size")?.Value ?? "0");
            IsStatic = bool.Parse(element.Attribute("is_static")?.Value ?? "false");
            DefaultVehicle = element.Attribute("default_vehicle")?.Value ?? null;
            IsInvisibleVehicle = bool.Parse(element.Attribute("is_invisible_vehicle")?.Value ?? "false");

            var transform = element.Element("transform");
            var size = element.Element("size");

            CreateInteractableRepresenative(PlaceEditArea(transform, size));
            BuildCollider();
        }
        public XElement SerializeToXML()
        {
            return new XElement("edit_area",
                new XAttribute("id", Name),
                ParentId != null ? new XAttribute("parent_id", ParentId) : null,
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
