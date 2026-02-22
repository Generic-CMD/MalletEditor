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
	public partial class StormworksDoorLogic :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksDoorLogic>,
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
		public StormworksDoorLogic()
		{
			AddToGroup(ElementType);
		}
		public string TargetA { get; set; }
		public string TargetB { get; set; }
		public string TargetMovable { get; set; }
		public int AnimDuration { get; set; }
		public int AnimDelay { get; set; }
		public int AnimDelayBack { get; set; }
		public bool IsOn { get; set; }
		public int Behavior { get; set; }
		private void BuildRepresentation()
		{
			Mesh = CreateLogicRepresentitive(0.5f, "res://src/EditorMaterials/Door2LogicMaterial.tres");
		}
		public static StormworksDoorLogic CreateDefault()
		{
			var obj = new StormworksDoorLogic()
			{
				Transform = Transform3D.Identity,
				IsOn = false,
				Behavior = 0,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var element = new XElement("logic");
			element.Add(
				TargetA != null ? new XAttribute("target_a", TargetA) : null,
				TargetB != null ? new XAttribute("target_b", TargetB) : null,
				TargetMovable != null ? new XAttribute("target_movable", TargetMovable) : null,
				AnimDuration != 0 ? new XAttribute("anim_duration", AnimDuration) : null,
				AnimDelay != 0 ? new XAttribute("anim_delay", AnimDelay) : null,
				AnimDelayBack != 0 ? new XAttribute("anim_delay_back", AnimDelayBack) : null,
				IsOn != false ? new XAttribute("is_on", IsOn) : null,
				Behavior != 0 ? new XAttribute("behavior", Behavior) : null
			);
			return element;
		}
		public static StormworksDoorLogic LoadFromXML(XElement xml)
		{
			var newElement = new StormworksDoorLogic()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				TargetA = xml.Attribute("target_a")?.Value,
				TargetB = xml.Attribute("target_b")?.Value,
				TargetMovable = xml.Attribute("target_movable")?.Value,
				AnimDuration = int.Parse(xml.Attribute("anim_duration")?.Value ?? "0"),
				AnimDelay = int.Parse(xml.Attribute("anim_delay")?.Value ?? "0"),
				AnimDelayBack = int.Parse(xml.Attribute("anim_delay_back")?.Value ?? "0"),
				IsOn = bool.Parse(xml.Attribute("is_on")?.Value ?? "false"),
				Behavior = int.Parse(xml.Attribute("behavior")?.Value ?? "0"),
			};
			newElement.BuildRepresentation();
			newElement.PositionObject(xml.Element("transform"));
			return newElement;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new DoorLogicPropertyExtension(this)
			);
		}
	}
}