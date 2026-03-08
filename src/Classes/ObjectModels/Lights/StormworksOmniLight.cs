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
	internal partial class OmniLightRepresentationMesh : SphereMesh
	{
		//Originally i was going to reuse this for the collider but then I didnt so here it stays.
		internal OmniLightRepresentationMesh(float radius)
		{
			Height = radius / 4;
			Radius = radius / 8;
			RadialSegments = 8;
			Rings = 4;
		}
	}
	public partial class StormworksOmniLight :
		MeshInstance3D,
		IStormworksLight,
		IStormworksLike,
		IStormworksLoadable<StormworksOmniLight>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "lights_omni";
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
		private MeshInstance3D LightNode{ get; set; }
		public float Radius { get; set; }
		public Color LightColor { get; set; } = new Color(255,255,255,255);
	
		public StormworksOmniLight()
		{
			SetNotifyLocalTransform(true);
			AddToGroup(ElementType);
		}
		public XElement SerializeToXML()
		{
			return new XElement("light",
				new XAttribute("radius", Radius),
				new XElement("color",
					new XAttribute("x", LightColor.R),
					new XAttribute("y", LightColor.G),
					new XAttribute("z", LightColor.B)
				)
			);
		}
		public static StormworksOmniLight LoadFromXML(XElement LightElement)
		{
			XElement transformElement = LightElement.Element("transform");
			var transform = StormworksTransformConverter.FromTransformElement(transformElement);

			var radius = float.Parse(LightElement.Attribute("radius")?.Value ?? "0");
			XElement ColorElement = LightElement.Element("color");
			// Take color as an overbright
			// considering a brightness reduction factor at a later point
			var color = new Color(
				float.Parse(ColorElement.Attribute("x")?.Value ?? "0"),
				float.Parse(ColorElement.Attribute("y")?.Value ?? "0"),
				float.Parse(ColorElement.Attribute("z")?.Value ?? "0")
			);

			var light = new StormworksOmniLight();
			light.Transform = transform;
			light.FromRadius(radius);
			light.BuildCollider();
			light.LightColor = color;
			light.SetColor(color);
			return light;
		}

		public Mesh FromRadius(float radius)
		{
			Radius = radius;
			//TODO: Potential optimization for instanced wireframe materials with the same color
			ShaderMaterial coloredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
			coloredWireframe.SetShaderParameter("albedo", LightColor);
			GD.Print("attempting new mesh");
			Mesh = new OmniLightRepresentationMesh(Radius);
			MaterialOverride = coloredWireframe;
			var collider = GetCollider();
			if (collider != null) collider.Shape = Mesh.CreateConvexShape(true);
			return Mesh;
		}
		public CollisionShape3D GetCollider()
		{
			foreach (var child in GetChildren())
			{
				if (child is StaticBody3D body)
				{
					return (CollisionShape3D)body.GetChild(0);
				}
			}
			return null;
		}
		public CollisionShape3D BuildCollider() 
		{
			CollisionShape3D collider = new();
			collider.Shape = Mesh.CreateConvexShape(true);
			StaticBody3D StaticBody3D = new();
			AddChild(StaticBody3D);
			StaticBody3D.AddChild(collider);
			return collider;
		}

		public void SetColor(Color color)
		{
			LightColor = color;
			var shader = (ShaderMaterial)MaterialOverride;
			shader.SetShaderParameter("albedo", LightColor);
		}
		public static StormworksOmniLight CreateDefault(float radius)
		{
			var light = new StormworksOmniLight();
			light.FromRadius(1f);
			light.BuildCollider();

			return light;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new StormworksPropertyExtension(this),
				new LightPropertyExtension(this),
				new OmniLightPropertyExtension(this)
			);
		}
	}
}