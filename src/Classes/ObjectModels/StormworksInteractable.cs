using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Extensions;
namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksInteractable :
		MeshInstance3D,
		IStormworksLike,
		IStormworksLoadable<StormworksInteractable>,
		ISelectable,
		IScaleDependant
	{
		#region IStormworksLike Properties Implementation
		public string Id { get; set; }
		public int GridSize { set; get; }
		public bool IsStatic { set; get; }
		public string ParentId { set; get; }
		public string ElementGroup { get; } = "interactables";
		public StormworksTileBase TileContainer { get; set; }
		public bool DefaultTransformSerialization { get; } = false;
		public SeasonalFlagType SeasonalFlag { set; get; }
		public int AssetId { get; set; }
		#endregion
		#region ISelectable Properties Implementation
		public bool Selectable { get; set; } = true;
		public bool Locked { get; set; } = false;
		public bool Scalable { get; set; } = true;

		public StaticBody3D ColliderBody { get; set; }

		public event EventHandler LocalTransformChanged;
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		#endregion
		public string Label { get; set; }
		public string TargetObjectId { get; set; }
		public InteractableType InteractType { get; set; }
		public override void _Ready()
		{
			AddToGroup(ElementGroup);
			SetNotifyLocalTransform(true);
		}
		internal partial class InteractableRepresentative : BoxMesh
		{
			internal InteractableRepresentative()
			{
				Size = Vector3.One;
				Material = GD.Load<StandardMaterial3D>(@"res://src/EditorMaterials/InteractableMaterial.tres");
			}
		}
		private void BuildRepresentation()
		{
			Mesh = new InteractableRepresentative();
		}
		public static StormworksInteractable CreateDefault()
		{
			var obj = new StormworksInteractable()
			{
				Transform = Transform3D.Identity,
				Id = "interactable",
				Label = string.Empty,
				InteractType = InteractableType.Mechanical,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public CollisionShape3D BuildCollider()
		{
			if (ColliderBody != null) ColliderBody.QueueFree();
			StaticBody3D MeshStat = new();
			CollisionShape3D Collider = new();
			Collider.Shape = Mesh.CreateTrimeshShape();
			MeshStat.AddChild(Collider);
			AddChild(MeshStat);
			ColliderBody = MeshStat;
			return Collider;
		}
		private void PlaceInteractable(XElement transform, XElement size)
		{
			Transform = StormworksTransformConverter.FromTransformElement(transform);
			Scale = new Vector3(
				float.Parse(size.Attribute("x")?.Value ?? "1"),
				float.Parse(size.Attribute("y")?.Value ?? "1"),
				float.Parse(size.Attribute("z")?.Value ?? "1")
			);
		}
		public static StormworksInteractable LoadFromXML(XElement element)
		{
			var InteractInt = int.Parse(element.Attribute("interact_type")?.Value ?? "0");
			var interactable = new StormworksInteractable()
			{
				TargetObjectId = element.Attribute("target_object_id")?.Value ?? null,
				Label = element.Attribute("label")?.Value ?? string.Empty,
				InteractType = (InteractableType)InteractInt
			};
			var transform = element.Element("transform");
			var size = element.Element("size");
			interactable.BuildRepresentation();
			interactable.PlaceInteractable(transform, size);
			return interactable;
		}
		public XElement SerializeToXML()
		{
			Transform3D localizedTransform = GlobalTransform.LocalizeTransformPositionTo(TileContainer.GlobalTransform);
			XElement transformElement;
			if (localizedTransform != Transform3D.Identity)
			{
				var modifiedTransform = new Transform3D(localizedTransform.Basis.Orthonormalized(), localizedTransform.Origin);
				transformElement = StormworksTransformConverter.ToTransformElement(modifiedTransform);
			}
			else
			{
				transformElement = null;
			}
			return new XElement("interactable",
				TargetObjectId != null ? new XAttribute("target_object_id", TargetObjectId) : null,
				Label != string.Empty ? new XAttribute("label", Label) : null,
				InteractType != InteractableType.Mechanical ? new XAttribute("interact_type", (int)InteractType) : null,
				transformElement,
				new XElement("size",
					new XAttribute("x", Scale.X),
					new XAttribute("y", Scale.Y),
					new XAttribute("z", Scale.Z)
				)
			);
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new StormworksPropertyExtension(this),
				new InteractablePropertyExtension(this)
			);
		}
	}
}