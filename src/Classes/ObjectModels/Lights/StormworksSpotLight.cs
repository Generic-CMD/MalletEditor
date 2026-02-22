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
	internal partial class SpotLightMeshRepresentation : CylinderMesh
	{
		//TODO: Might want to change this out for just a sphere, since really big spotlights can be accidentally selected(?).

		internal SpotLightMeshRepresentation(float lightRange, float spotFov)
		{
			Height = lightRange;
			BottomRadius = 0;
			TopRadius = spotFov * 10;
			//attempt to reduce polys on mesh for sake of visiblity (wireframe texture gets crowded quickly)
			Rings = 4;
			RadialSegments = 8;
			CapBottom = false;
			CapTop = false;
		}
	}
	public partial class StormworksSpotLight :
		SpotLight3D,
		IStormworksLike,
		IStormworksLoadable<StormworksSpotLight>,
		IStormworksLight,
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
		ShaderMaterial WireframeMaterial;
		public float LightRange { set; get; } = 0.2f;
		public float LightFOV { set; get; } = 2.0f;
		private MeshInstance3D LightRepresentation { set; get; }
		private Node3D SubCollider { set; get; }

		public StormworksSpotLight()
		{
			SetNotifyLocalTransform(true);
			AddToGroup(ElementType);
		}
		public override void _Ready()
		{
			WireframeMaterial = GD.Load<ShaderMaterial>("res://StormworksMaterials/Wireframe.tres");
			CreateLightRepresentation();
			BuildCollider();
		}
		public XElement SerializeToXML()
		{
			return new XElement("light",
			new XAttribute("range", LightRange),
			new XAttribute("fov", LightFOV),
			//TODO: theoretically this is moddable, but i have yet to see anyone change it.
			//also i dont know if the game crashes if this is ommited.
			new XAttribute("texture", "graphics/ies/ies_default.txtr"),
			new XAttribute("is_render_halo", false),
				new XElement("color",
					new XAttribute("x", LightColor.R),
					new XAttribute("y", LightColor.G),
					new XAttribute("z", LightColor.B)
				)
			);
		}
		public CollisionShape3D BuildCollider()
		{
			if (SubCollider != null)
			{
				RemoveChild(SubCollider);
				SubCollider.QueueFree();
				SubCollider = null;
			}
			StaticBody3D StaticBody3D = new StaticBody3D();
			CollisionShape3D MeshCollider = new CollisionShape3D();
			CylinderMesh colliderShape = new SpotLightMeshRepresentation(LightRange, LightFOV);
			MeshCollider.RotateObjectLocal(new Vector3(1, 0, 0), Mathf.DegToRad(90));
			MeshCollider.Position = new Vector3(0, 0, LightRange / 2);
			MeshCollider.Shape = colliderShape.CreateTrimeshShape();
			StaticBody3D.AddChild(MeshCollider);
			AddChild(StaticBody3D);
			SubCollider = StaticBody3D;
			return MeshCollider;
		}
		public static StormworksSpotLight LoadFromXML(XElement lightElement)
		{
			XElement TransformElement = lightElement.Element("transform");
			//define position of light - refer to StormworksTransformConverter, but basically just creating a basis 

			var idElement = lightElement.Attribute("id");
			var id = idElement?.Value ?? null;

			float range = float.Parse(lightElement.Attribute("range")?.Value ?? "0");
			float fov = float.Parse(lightElement.Attribute("fov")?.Value ?? "0");

			var transform = StormworksTransformConverter.FromTransformElement(TransformElement);

			XAttribute parent_id = lightElement.Attribute("parent_id");
			var parentId = parent_id?.Value ?? null;

			XAttribute seasonalFlagAttribute = lightElement.Attribute("seasonal_flags");
			var seasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

			XElement ColorElement = lightElement.Element("color");
			// Take color as an overbright -- considering a brightness reduction factor at a later point.
			var color = new Color(
				float.Parse(ColorElement.Attribute("x")?.Value ?? "0"), 
				float.Parse(ColorElement.Attribute("y")?.Value ?? "0"), 
				float.Parse(ColorElement.Attribute("z")?.Value ?? "0")
			);
			var light = new StormworksSpotLight()
			{
				LightColor = color,
				LightRange = range,
				LightFOV = fov,
				Id = id,
				ParentId = parentId,
				Transform = transform
			};
			return light;
		}
		public static StormworksSpotLight CreateDefault()
		{
			return new StormworksSpotLight()
			{
				LightColor = new Color(1, 1, 1),
				Transform = Transform3D.Identity,
				LightRange = 0.2f,
				LightFOV = 2.0f,
			};
		}
		private void CreateLightRepresentation()
		{
			if (LightRepresentation != null)
			{
				RemoveChild(LightRepresentation);
				LightRepresentation.QueueFree();
				LightRepresentation = null;
			}
			MeshInstance3D RepresentitiveMesh = new MeshInstance3D();
			ShaderMaterial CustomColoredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
			CustomColoredWireframe.SetShaderParameter("albedo", LightColor);

			RepresentitiveMesh.Mesh = new SpotLightMeshRepresentation(LightRange, LightFOV);
			RepresentitiveMesh.MaterialOverride = CustomColoredWireframe;
			RepresentitiveMesh.RotateObjectLocal(new Vector3(1, 0, 0), Mathf.DegToRad(90));
			RepresentitiveMesh.Position = new Vector3(0, 0, LightRange / 2);
			LightRepresentation = RepresentitiveMesh;
			AddChild(RepresentitiveMesh);
		}
		public new void SetColor(Color color)
		{
			LightColor = color;
			var shader = (ShaderMaterial)LightRepresentation.MaterialOverride;
			shader.SetShaderParameter("albedo", LightColor);
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new LightPropertyExtension(this),
				new SpotLightPropertyExtension(this)
			);
		}
	}
}
