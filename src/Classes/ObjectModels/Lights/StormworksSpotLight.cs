using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.PropertyMenu.Extensions.Lights;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;

namespace Mallet.src.Classes.ObjectModels
{
	internal partial class SpotLightMeshRepresentation : CylinderMesh
	{
		internal SpotLightMeshRepresentation(float lightRange, float spotFov)
		{
			Height = lightRange;
			BottomRadius = 0;
			TopRadius = spotFov * 10;
			Rings = 4;
			RadialSegments = 8;
			CapBottom = false;
			CapTop = false;
		}
	}
	public partial class StormworksSpotLight :
		MeshInstance3D,
		IStormworksLike,
		IStormworksLoadable<StormworksSpotLight>,
		IStormworksLight,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementGroup { get; } = "lights_spot";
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

		ShaderMaterial WireframeMaterial = GD.Load<ShaderMaterial>("res://StormworksMaterials/Wireframe.tres");
		public float LightRange { get; set; } = 100f;
		public float LightFOV { get; set; } = 2.0f;
		public Color LightColor { get; set; } = new Color(1, 1, 1);
		private MeshInstance3D LightRepresentation { get; set; }

		public StormworksSpotLight()
		{
			SetNotifyLocalTransform(true);
			AddToGroup(ElementGroup);
		}

		public Mesh FromRangeFov(float range, float fov)
		{
			LightRange = range;
			LightFOV = fov;

			if (LightRepresentation != null)
			{
				RemoveChild(LightRepresentation);
				LightRepresentation.QueueFree();
				LightRepresentation = null;
			}

			ShaderMaterial coloredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
			coloredWireframe.SetShaderParameter("albedo", LightColor);

			LightRepresentation = new MeshInstance3D();
			LightRepresentation.Mesh = new SpotLightMeshRepresentation(LightRange, LightFOV);
			LightRepresentation.MaterialOverride = coloredWireframe;
			LightRepresentation.RotateObjectLocal(new Vector3(1, 0, 0), Mathf.DegToRad(90));
			LightRepresentation.Position = new Vector3(0, 0, LightRange / 2);
			AddChild(LightRepresentation);

			var collider = GetCollider();
			if (collider != null)
			{
				collider.Shape = LightRepresentation.Mesh.CreateTrimeshShape();
				collider.Position = new Vector3(0, 0, LightRange / 2);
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
			collider.Shape = LightRepresentation.Mesh.CreateTrimeshShape();
			collider.RotateObjectLocal(new Vector3(1, 0, 0), Mathf.DegToRad(90));
			collider.Position = new Vector3(0, 0, LightRange / 2);
			StaticBody3D staticBody = new();
			AddChild(staticBody);
			staticBody.AddChild(collider);
			return collider;
		}

		public void SetColor(Color color)
		{
			LightColor = color;
			var shader = (ShaderMaterial)LightRepresentation.MaterialOverride;
			shader.SetShaderParameter("albedo", LightColor);
		}

		public XElement SerializeToXML()
		{
			return new XElement("light",
				new XAttribute("range", LightRange),
				new XAttribute("fov", LightFOV),
				new XAttribute("texture", "graphics/ies/ies_default.txtr"),
				new XAttribute("is_render_halo", false),
				new XElement("color",
					new XAttribute("x", LightColor.R),
					new XAttribute("y", LightColor.G),
					new XAttribute("z", LightColor.B)
				)
			);
		}

		public static StormworksSpotLight LoadFromXML(XElement lightElement)
		{
			var transform = StormworksTransformConverter.FromTransformElement(lightElement.Element("transform"));
			float range = float.Parse(lightElement.Attribute("range")?.Value ?? "0");
			float fov = float.Parse(lightElement.Attribute("fov")?.Value ?? "0");
			XElement colorElement = lightElement.Element("color");
			var color = new Color(
				float.Parse(colorElement.Attribute("x")?.Value ?? "0"),
				float.Parse(colorElement.Attribute("y")?.Value ?? "0"),
				float.Parse(colorElement.Attribute("z")?.Value ?? "0")
			);
			var light = new StormworksSpotLight();
			light.Transform = transform;
			light.LightColor = color;
			light.FromRangeFov(range, fov);
			light.BuildCollider();
			light.SetColor(color);
			return light;
		}

		public static StormworksSpotLight CreateDefault()
		{
			var light = new StormworksSpotLight();
			light.FromRangeFov(100f, 2.0f);
			light.BuildCollider();
			return light;
		}

		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new StormworksPropertyExtension(this),
				new LightPropertyExtension(this),
				new SpotLightPropertyExtension(this)
			);
		}
	}
}