using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.PropertyMenu.Extensions.Lights;
using Mallet.src.Classes.Resources;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;

namespace Mallet.src.Classes.ObjectModels
{
	internal partial class TubeLightRepresentiveMesh : CylinderMesh
	{
		internal TubeLightRepresentiveMesh(float radius, float length)
		{
			BottomRadius = radius;
			TopRadius = radius;
			Height = length;
			RadialSegments = 8;
			Rings = 4;
		}
	}
	public partial class StormworksTubeLight :
		MeshInstance3D,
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

		ShaderMaterial WireframeMaterial = GodotResourceServer.Get<ShaderMaterial>("res://StormworksMaterials/Wireframe.tres");
		private MeshInstance3D LightRepresentation { get; set; }
		public float Radius { get; set; } = 1.0f;
		public float Length { get; set; } = 1.0f;
		public Color LightColor { get; set; } = new Color(1, 1, 1);

		public StormworksTubeLight()
		{
			SetNotifyLocalTransform(true);
			AddToGroup(ElementType);
		}

		private ShaderMaterial coloredWireframe;
		public Mesh FromRadiusLength(float radius, float length)
		{
			Radius = radius;
			Length = length;

			if (LightRepresentation != null)
			{
				RemoveChild(LightRepresentation);
				LightRepresentation.QueueFree();
				LightRepresentation = null;
			}

			coloredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
			coloredWireframe.SetShaderParameter("albedo", LightColor);

			LightRepresentation = new MeshInstance3D();
			LightRepresentation.Mesh = new TubeLightRepresentiveMesh(Radius, Length);
			GodotResourceServer.SetMaterialOverride(LightRepresentation, coloredWireframe);
			LightRepresentation.RotateObjectLocal(new Vector3(0, 0, 1), Mathf.DegToRad(90));
			AddChild(LightRepresentation);

			var collider = GetCollider();
			if (collider != null)
			{
				collider.Shape = new CylinderShape3D() { Radius = Radius, Height = Length };
			}

			return LightRepresentation.Mesh;
		}

		public CollisionShape3D GetCollider()
		{
			foreach (var child in GetChildren())
			{
				if (child is StaticBody3D body)
					return (CollisionShape3D)body.GetChild(0);
			}
			return null;
		}

		public CollisionShape3D BuildCollider()
		{
			CollisionShape3D collider = new();
			collider.Shape = new CylinderShape3D() { Radius = Radius, Height = Length };
			collider.RotateObjectLocal(new Vector3(0, 0, 1), Mathf.DegToRad(90));
			StaticBody3D staticBody = new();
			AddChild(staticBody);
			staticBody.AddChild(collider);
			return collider;
		}

		public void SetColor(Color color)
		{
			LightColor = color;
			coloredWireframe.SetShaderParameter("albedo", LightColor);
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

		public static StormworksTubeLight LoadFromXML(XElement lightElement)
		{
			var transform = StormworksTransformConverter.FromTransformElement(lightElement.Element("transform"));
			var radius = float.Parse(lightElement.Attribute("radius")?.Value ?? "0");
			var length = float.Parse(lightElement.Attribute("length")?.Value ?? "0");
			XElement colorElement = lightElement.Element("color");
			var color = new Color(
				float.Parse(colorElement.Attribute("x")?.Value ?? "0"),
				float.Parse(colorElement.Attribute("y")?.Value ?? "0"),
				float.Parse(colorElement.Attribute("z")?.Value ?? "0")
			);
			var light = new StormworksTubeLight();
			light.Transform = transform;
			light.LightColor = color;
			light.FromRadiusLength(radius, length);
			light.SetColor(color);
			return light;
		}

		public static StormworksTubeLight CreateDefault()
		{
			var light = new StormworksTubeLight();
			light.FromRadiusLength(1.0f, 1.0f);
			light.BuildCollider();
			return light;
		}

		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new StormworksPropertyExtension(this),
				new LightPropertyExtension(this),
				new TubeLightPropertyExtension(this)
			);
		}
	}
}