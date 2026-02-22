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
	public partial class StormworksLightLogic :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksLightLogic>,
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
		public StormworksLightLogic()
		{
			AddToGroup(ElementType);
		}
		public string Target { get; set; }
		public bool IsOn { get; set; }
		public bool IsFlashing { get; set; }
		public float FlickerDuration { get; set; }
		public float FlashOnDuration { get; set; }
		public float FlashOffDuration { get; set; }
		private void BuildRepresentation()
		{
			Mesh = CreateLogicRepresentitive(0.5f, "res://src/EditorMaterials/LightLogicMaterial.tres");
		}
		public static StormworksLightLogic CreateDefault()
		{
			var obj = new StormworksLightLogic()
			{
				Transform = Transform3D.Identity,
				IsOn = false,
				IsFlashing = false,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var element = new XElement("logic");
			element.Add(
				Target != null ? new XAttribute("target", Target) : null,
				IsOn != false ? new XAttribute("is_on", IsOn) : null,
				IsFlashing != false ? new XAttribute("is_flashing", IsFlashing) : null,
				FlickerDuration != 0 ? new XAttribute("flicker_duration", FlickerDuration) : null,
				FlashOnDuration != 0 ? new XAttribute("flash_on_duration", FlashOnDuration) : null,
				FlashOffDuration != 0 ? new XAttribute("flash_off_duration", FlashOffDuration) : null
			);
			return element;
		}
		public static StormworksLightLogic LoadFromXML(XElement xml)
		{
			var newElement = new StormworksLightLogic()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				Target = xml.Attribute("target")?.Value,
				IsOn = bool.Parse(xml.Attribute("is_on")?.Value ?? "false"),
				IsFlashing = bool.Parse(xml.Attribute("is_flashing")?.Value ?? "false"),
				FlickerDuration = float.Parse(xml.Attribute("flicker_duration")?.Value ?? "0"),
				FlashOnDuration = float.Parse(xml.Attribute("flash_on_duration")?.Value ?? "0"),
				FlashOffDuration = float.Parse(xml.Attribute("flash_off_duration")?.Value ?? "0"),
			};
			newElement.BuildRepresentation();
			newElement.PositionObject(xml.Element("transform"));
			return newElement;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new LightLogicPropertyExtension(this)
			);
		}
	}
}