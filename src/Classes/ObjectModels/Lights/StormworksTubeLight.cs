using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;
using System;
using System.Xml.Linq;

namespace Mallet.src.Classes.ObjectModels
{
	internal partial class TubeLightRepresentiveMesh : CylinderMesh
	{
		//Originally i was going to reuse this for the collider but then I didnt so here it stays.
		internal TubeLightRepresentiveMesh(float radius,float length)
		{
			BottomRadius = radius;
			TopRadius = radius;
			Height = length;
			RadialSegments = 8;
			Rings = 4;
		}
	}
	public partial class StormworksTubeLight :
		OmniLight3D,
		IStormworksLight,
		IStormworksLike,
		IStormworksLoadable<StormworksTubeLight>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "lights_tube";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = true;
		public StormworksTileBase TileContainer { get; set; }

		public int AssetId { get; set; }
		#endregion
		#region ISelectable Properties Implementation
		public bool Selectable { get; set; } = true;
		public bool Locked { get; set; } = false;
		public bool Scalable { get; set; } = false;

		public event EventHandler LocalTransformChanged;
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		#endregion
		ShaderMaterial WireframeMaterial;
		private MeshInstance3D LightRepresentation { get; set; }
		private Node3D Collider { get; set; }
		public float Radius { get; set; } = 1.0f;
		public float Length { get; set; } = 1.0f;
		public StormworksTubeLight()
		{
			SetNotifyLocalTransform(true);
			AddToGroup(ElementType);
		}
		public XElement SerializeToXML()
		{
			return new XElement("light",
				new XAttribute("radius", Radius),
				new XAttribute("length", Length),
				new XElement("color",
					new XAttribute("x", LightColor.R),
					new XAttribute("y", LightColor.G),
					new XAttribute("z", LightColor.B)
				)
			);
		}
		public override void _Ready()
		{
			WireframeMaterial = GD.Load<ShaderMaterial>("res://StormworksMaterials//Wireframe.tres");
			SetRadius(Radius);
		}
		public CollisionShape3D BuildCollider()
		{
			if (Collider != null)
			{
				RemoveChild(Collider);
				Collider.QueueFree();
				Collider = null;
			}
			SphereShape3D colliderShape = new()
			{
				Radius = Radius / 8
			};
			CollisionShape3D collider = new();
			collider.Shape = colliderShape;
			StaticBody3D StaticBody3D = new();
			AddChild(StaticBody3D);
			StaticBody3D.AddChild(collider);
			Collider = StaticBody3D;
			return collider;
		}
		private MeshInstance3D CreateLightRepresenation()
		{
			if (LightRepresentation != null)
			{
				RemoveChild(LightRepresentation);
				LightRepresentation.QueueFree();
				LightRepresentation = null;
			}
			MeshInstance3D representitiveMesh = new();

			//TODO: Potential optimization for instanced wireframe materials with the same colors
			ShaderMaterial coloredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
			coloredWireframe.SetShaderParameter("albedo", LightColor);
			representitiveMesh.Mesh = new TubeLightRepresentiveMesh(Radius,Length);
			representitiveMesh.MaterialOverride = coloredWireframe;
			AddChild(representitiveMesh);
			LightRepresentation = representitiveMesh;
			return representitiveMesh;
		}
		public static StormworksTubeLight LoadFromXML(XElement LightElement)
		{
			XElement TransformElement = LightElement.Element("transform");

			var transform = StormworksTransformConverter.FromTransformElement(TransformElement);

			XAttribute idAttribute = TransformElement.Attribute("id");
			var id = idAttribute?.Value ?? null;

			XAttribute parentIdAttribute = LightElement.Attribute("parent_id");
			var parentId = parentIdAttribute?.Value ?? null;

			XAttribute seasonalFlagAttribute = LightElement.Attribute("seasonal_flags");
			var seasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

			var radius = float.Parse(LightElement.Attribute("radius")?.Value ?? "0");
			var length = float.Parse(LightElement.Attribute("length")?.Value ?? "0");
			XElement ColorElement = LightElement.Element("color");
			// Take color as an overbright -- considering a brightness reduction factor at a later point.

			var color = new Color(
				float.Parse(ColorElement.Attribute("x")?.Value ?? "0"),
				float.Parse(ColorElement.Attribute("y")?.Value ?? "0"),
				float.Parse(ColorElement.Attribute("z")?.Value ?? "0")
			);

			var light = new StormworksTubeLight()
			{
				LightColor = color,
				Transform = transform,
				Radius = radius,
				Length = length,
				ParentId = parentId,
				Id = id,
				SeasonalFlag = seasonalFlag
			};
			return light;
		}
		public new void SetColor(Color color)
		{
			LightColor = color;
			var shader = (ShaderMaterial)LightRepresentation.MaterialOverride;
			shader.SetShaderParameter("albedo", LightColor);
		}
		public static StormworksTubeLight CreateDefault()
		{
			return new StormworksTubeLight()
			{
				LightColor = new Color(1, 1, 1),
				Transform = Transform3D.Identity,
				Radius = 1.0f,
			};
		}
		public void SetRadius(float radius)
		{
			Radius = radius;
			CreateLightRepresenation();
			BuildCollider();
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new LightPropertyExtension(this),
				new TubeLightPropertyExtension(this)
			);
		}
	}
}