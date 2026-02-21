using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.Tile;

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
		IStormworksLike,
		IStormworksLoadable<StormworksEditArea>,
		ISelectable
    {
		#region IStormworksLike Properties Implementation
		public string Id { get; set; }
        public int GridSize { set; get; }
        public bool IsStatic { set; get; }
        public string ParentId { set; get; }
        public string ElementType { get; } = "edit_areas";
        public StormworksTileBase TileContainer { get; set; }
		public bool DefaultTransformSerialization { get; } = true;
		public SeasonalFlagType SeasonalFlag { set; get; }
		public bool IsInAsset { get; set; }
		public string AssetName { get; set; }
		#endregion
		#region ISelectable Properties Implementation
		public bool Selectable { get; set; } = true;
		public bool Locked { get; set; } = false;
		public bool Scalable { get; set; } = true;
		public event EventHandler LocalTransformChanged;
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		#endregion
		public string DefaultVehicle { set; get; }
        public bool IsInvisibleVehicle { set; get; }
		private StormworksEditArea()
		{
			SetNotifyLocalTransform(true);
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
        private Vector3 PlaceEditArea(XElement size)
        {
            return new Vector3();
        }
		public static StormworksEditArea LoadFromXML(XElement element)
		{
			var transformElement = element.Element("transform");
			var transform = StormworksTransformConverter.FromTransformElement(transformElement);
			GD.Print(element);
			var sizeElement = element.Element("size");
			if (sizeElement is null)
			{
				throw new NotImplementedException("Editarea has no size element");
			}
			var size = new Vector3(
				float.Parse(sizeElement.Attribute("x")?.Value ?? "0"),
				float.Parse(sizeElement.Attribute("y")?.Value ?? "0"),
				float.Parse(sizeElement.Attribute("z")?.Value ?? "0")
			);
			var mesh = new EditAreaRepresentative(size);
			var editArea = new StormworksEditArea()
			{
				//TODO: is this a default?
				Id = element.Attribute("id")?.Value ?? "editarea",
				ParentId = element.Attribute("parent_id")?.Value ?? null,
				SeasonalFlag = (SeasonalFlagType)int.Parse(element.Attribute("seasonal_flags")?.Value ?? "0"),
				GridSize = int.Parse(element.Attribute("grid_size")?.Value ?? "0"),
				IsStatic = bool.Parse(element.Attribute("is_static")?.Value ?? "false"),
				DefaultVehicle = element.Attribute("default_vehicle")?.Value ?? null,
				IsInvisibleVehicle = bool.Parse(element.Attribute("is_invisible_vehicle")?.Value ?? "false"),
				Mesh = mesh,
				Transform = transform
			};
			return editArea;
		}
        public XElement SerializeToXML()
        {
			return new XElement("edit_area",
				GridSize != 0 ? new XAttribute("grid_size", GridSize) : null,
				IsStatic != false ? new XAttribute("is_static", IsStatic) : null,
				DefaultVehicle != null ? new XAttribute("default_vehicle", DefaultVehicle) : null,
				IsInvisibleVehicle != false ? new XAttribute("is_invisible_vehicle", IsInvisibleVehicle) : null,
				new XElement("size",
					new XAttribute("x",Scale.X),
					new XAttribute("y",Scale.Y),
					new XAttribute("z",Scale.Z)
				)
			);
        }
        public PropertyExtensionGroup GetMenuExtension()
        {
            return new PropertyExtensionGroup(
				new EditAreaPropertyExtension(this)
			);
        }
    }
}
