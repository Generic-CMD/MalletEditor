using System;
using System.Globalization;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;
using Mallet.src.Enum;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksVolcanoMarker :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksVolcanoMarker>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "volcano_markers";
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
		public StormworksVolcanoMarker()
		{
			AddToGroup(ElementType);
		}
		public float Radius { get; set; }
		public float Height { get; set; }
		public string HeightmapFilename { get; set; }
		public float EruptionRadius { get; set; }
		public string ParticleEffect { get; set; }
		public float ParticleRadius { get; set; }
		public Vector3 HeightmapSize { get; set; }
		public Vector3 ParticleOffset { get; set; }
		private void BuildRepresentation()
		{
			Mesh = CreateObjectRepresentitive(new Vector3(15, 15, 15), "res://src/EditorMaterials/VolcanoMarkerMaterial.tres");
		}
		public static StormworksVolcanoMarker CreateDefault()
		{
			var obj = new StormworksVolcanoMarker()
			{
				Transform = Transform3D.Identity,
				Radius = 1f,
				Height = 1f,
				EruptionRadius = 1f,
				ParticleRadius = 1f,
				HeightmapSize = Vector3.Zero,
				ParticleOffset = Vector3.Zero,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var element = new XElement("volcano");
			element.Add(
				Radius != 0 ? new XAttribute("radius", Radius.ToString()) : null,
				Height != 0 ? new XAttribute("height", Height.ToString()) : null,
				HeightmapFilename != null ? new XAttribute("heightmap_filename", HeightmapFilename) : null,
				EruptionRadius != 0 ? new XAttribute("eruption_radius", EruptionRadius.ToString()) : null,
				ParticleEffect != null ? new XAttribute("particle_effect", ParticleEffect) : null,
				ParticleRadius != 0 ? new XAttribute("particle_radius", ParticleRadius.ToString()) : null
			);
			var heightmapSizeEl = new XElement("heightmap_size");
			if (HeightmapSize.X != 0) heightmapSizeEl.Add(new XAttribute("x", HeightmapSize.X.ToString()));
			if (HeightmapSize.Y != 0) heightmapSizeEl.Add(new XAttribute("y", HeightmapSize.Y.ToString()));
			if (HeightmapSize.Z != 0) heightmapSizeEl.Add(new XAttribute("z", HeightmapSize.Z.ToString()));
			element.Add(heightmapSizeEl);
			var particleOffsetEl = new XElement("particle_offset");
			if (ParticleOffset.X != 0) particleOffsetEl.Add(new XAttribute("x", ParticleOffset.X.ToString()));
			if (ParticleOffset.Y != 0) particleOffsetEl.Add(new XAttribute("y", ParticleOffset.Y.ToString()));
			if (ParticleOffset.Z != 0) particleOffsetEl.Add(new XAttribute("z", ParticleOffset.Z.ToString()));
			element.Add(particleOffsetEl);
			return element;
		}
		public static StormworksVolcanoMarker LoadFromXML(XElement xml)
		{
			var heightmapSizeEl = xml.Element("heightmap_size");
			var particleOffsetEl = xml.Element("particle_offset");
			var newElement = new StormworksVolcanoMarker()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				Radius = float.Parse(xml.Attribute("radius")?.Value ?? "0"),
				Height = float.Parse(xml.Attribute("height")?.Value ?? "0"),
				HeightmapFilename = xml.Attribute("heightmap_filename")?.Value,
				EruptionRadius = float.Parse(xml.Attribute("eruption_radius")?.Value ?? "0"),
				ParticleEffect = xml.Attribute("particle_effect")?.Value,
				ParticleRadius = float.Parse(xml.Attribute("particle_radius")?.Value ?? "0"),
				HeightmapSize = ParseVec3(heightmapSizeEl),
				ParticleOffset = ParseVec3(particleOffsetEl),
			};
			newElement.BuildRepresentation();
			newElement.PositionObject(xml.Element("transform"));
			return newElement;
		}
		private static Vector3 ParseVec3(XElement el)
		{
			if (el == null) return Vector3.Zero;
			return new Vector3(
				float.Parse(el.Attribute("x")?.Value ?? "0"),
				float.Parse(el.Attribute("y")?.Value ?? "0"),
				float.Parse(el.Attribute("z")?.Value ?? "0")
			);
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new VolcanoMarkerPropertyExtension(this)
			);
		}
	}
}