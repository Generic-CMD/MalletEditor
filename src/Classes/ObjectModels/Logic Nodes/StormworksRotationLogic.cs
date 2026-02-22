using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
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
	public partial class StormworksRotationLogic :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksRotationLogic>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "meshes";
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
		public StormworksRotationLogic()
		{
			AddToGroup(ElementType);
		}
		public string Target { get; set; }
		public bool IsOn { get; set; }
		public bool IsUseWindSpeed { get; set; }
		public Vector3 RotationDelta { get; set; }
		private void BuildRepresentation()
		{
			Mesh = CreateLogicRepresentitive(0.5f, "res://src/EditorMaterials/RotationLogicMaterial.tres");
		}
		public static StormworksRotationLogic CreateDefault()
		{
			var obj = new StormworksRotationLogic()
			{
				Transform = Transform3D.Identity,
				IsOn = false,
				IsUseWindSpeed = false,
				RotationDelta = Vector3.Zero,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var deltaElement = new XElement("delta_rotation");
			deltaElement.Add(
				RotationDelta.X != 0 ? new XAttribute("x", RotationDelta.X) : null,
				RotationDelta.Y != 0 ? new XAttribute("y", RotationDelta.Y) : null,
				RotationDelta.Z != 0 ? new XAttribute("z", RotationDelta.Z) : null
			);
			var element = new XElement("logic");
			element.Add(
				Target != null ? new XAttribute("target", Target) : null,
				IsOn != false ? new XAttribute("is_on", IsOn) : null,
				IsUseWindSpeed != false ? new XAttribute("is_use_wind_speed", IsUseWindSpeed) : null,
				deltaElement
			);
			return element;
		}
		public static StormworksRotationLogic LoadFromXML(XElement xml)
		{
			var deltaElement = xml.Element("delta_rotation");
			var newElement = new StormworksRotationLogic()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				Target = xml.Attribute("target")?.Value,
				IsOn = bool.Parse(xml.Attribute("is_on")?.Value ?? "false"),
				IsUseWindSpeed = bool.Parse(xml.Attribute("is_use_wind_speed")?.Value ?? "false"),
				RotationDelta = new Vector3(float.Parse(deltaElement.Attribute("x")?.Value ?? "0"), float.Parse(deltaElement.Attribute("y")?.Value ?? "0"), float.Parse(deltaElement.Attribute("z")?.Value ?? "0"))
			};
			newElement.BuildRepresentation();
			newElement.PositionObject(xml.Element("transform"));
			return newElement;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new RotationLogicPropertyExtension(this)
			);
		}
	}
}