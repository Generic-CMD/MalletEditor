using System;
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
	public partial class StormworksHangarDoorLogic :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksHangarDoorLogic>,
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
		public StormworksHangarDoorLogic()
		{
			AddToGroup(ElementType);
		}
		public string[] TargetIds { get; set; } = new string[8];
		public int TriggerOnDelay { get; set; }
		public int CooldownTime { get; set; }
		private void BuildRepresentation()
		{
			Mesh = CreateLogicRepresentitive(0.5f, "res://src/EditorMaterials/HangerDoorLogicMaterial.tres");
		}
		public static StormworksHangarDoorLogic CreateDefault()
		{
			var obj = new StormworksHangarDoorLogic()
			{
				Transform = Transform3D.Identity,
				TargetIds = new string[8],
				TriggerOnDelay = 0,
				CooldownTime = 0,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var element = new XElement("logic");
			for (int i = 0; i < 8; i++)
			{
				if (TargetIds[i] != null)
					element.Add(new XAttribute($"target_id_{i}", TargetIds[i]));
			}
			if (TriggerOnDelay != 0) element.Add(new XAttribute("trigger_on_delay", TriggerOnDelay));
			if (CooldownTime != 0) element.Add(new XAttribute("cooldown_time", CooldownTime));
			return element;
		}
		public static StormworksHangarDoorLogic LoadFromXML(XElement xml)
		{
			var targets = new string[8];
			for (int i = 0; i < 8; i++)
				targets[i] = xml.Attribute($"target_id_{i}")?.Value;
			var newElement = new StormworksHangarDoorLogic()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				TargetIds = targets,
				TriggerOnDelay = int.Parse(xml.Attribute("trigger_on_delay")?.Value ?? "0"),
				CooldownTime = int.Parse(xml.Attribute("cooldown_time")?.Value ?? "0"),
			};
			newElement.BuildRepresentation();
			newElement.PositionObject(xml.Element("transform"));
			return newElement;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new HangarDoorLogicPropertyExtension(this)
			);
		}
	}
}