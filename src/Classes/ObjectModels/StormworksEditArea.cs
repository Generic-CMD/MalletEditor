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
	internal partial class EditAreaRepresentative : BoxMesh
	{
		internal EditAreaRepresentative()
		{
			Size = Vector3.One;
			Material = GD.Load<StandardMaterial3D>(@"res://src//EditorMaterials/EditMaterial.tres");
		}
	}
	public partial class StormworksEditArea :
		MeshInstance3D,
		IStormworksLike,
		IStormworksLoadable<StormworksEditArea>,
		ISelectable,
		IScaleDependant
	{
		#region IStormworksLike Properties Implementation
		public string Id { get; set; }
		public int GridSize { set; get; }
		public bool IsStatic { set; get; }
		public string ParentId { set; get; }
		public string ElementGroup { get; } = "edit_areas";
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
		public string DefaultVehicle { set; get; }
		public bool IsInvisibleVehicle { set; get; }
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
		private void BuildRepresentation()
		{
			Mesh = new EditAreaRepresentative();
			
			var arrow = new MeshInstance3D();
			arrow.Mesh = GD.Load<Mesh>("res://objects/newarrow.tres");
			AddChild(arrow);
			arrow.Scale = new Vector3(2f, 0.5f, 0.1f);
			arrow.RotationDegrees = new Vector3(90f, 90f, 90f);
			arrow.Position = new Vector3(0 ,0f,0.2f);
			// arrow.Scale = new Vector3(1f, 1f, 1f);
			arrow.MaterialOverride = GD.Load<Material>("res://src/EditorMaterials/EditMaterial.tres");
		}
		public static StormworksEditArea CreateDefault()
		{
			var obj = new StormworksEditArea()
			{
				Transform = Transform3D.Identity,
				Scale = Vector3.One,
				Id = "editarea",
				GridSize = 0,
				IsStatic = false,
				IsInvisibleVehicle = false,
			};
			obj.BuildRepresentation();
			return obj;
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
			var editArea = new StormworksEditArea()
			{
				GridSize = int.Parse(element.Attribute("grid_size")?.Value ?? "0"),
				IsStatic = bool.Parse(element.Attribute("is_static")?.Value ?? "false"),
				DefaultVehicle = element.Attribute("default_vehicle")?.Value ?? null,
				IsInvisibleVehicle = bool.Parse(element.Attribute("is_invisible_vehicle")?.Value ?? "false"),
				Transform = transform
			};
			editArea.BuildRepresentation();
			editArea.Scale = new Vector3(
				float.Parse(sizeElement.Attribute("x")?.Value ?? "1"),
				float.Parse(sizeElement.Attribute("y")?.Value ?? "1"),
				float.Parse(sizeElement.Attribute("z")?.Value ?? "1")
			);
			return editArea;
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
			return new XElement("edit_area",
				GridSize != 0 ? new XAttribute("grid_size", GridSize) : null,
				IsStatic != false ? new XAttribute("is_static", IsStatic) : null,
				DefaultVehicle != null ? new XAttribute("default_vehicle", DefaultVehicle) : null,
				transformElement,
				IsInvisibleVehicle != false ? new XAttribute("is_invisible_vehicle", IsInvisibleVehicle) : null,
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
				new EditAreaPropertyExtension(this)
			);
		}
	}
}