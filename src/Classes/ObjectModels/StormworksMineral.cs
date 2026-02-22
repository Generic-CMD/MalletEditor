using System;
using System.Collections.Generic;
using System.Linq;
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
	public enum OreTypes
	{
		Coal,
		Iron,
		Aluminum,
		Gold,
		GoldRichDirt,
		Uranium
	}
	public partial class StormworksMineral :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksMineral>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "mineral_rocks";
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
		public StormworksMineral()
		{
			AddToGroup(ElementType);
		}
		public int OreType { get; set; }
		private void BuildRepresentation()
		{
			Mesh = CreateObjectRepresentitive(new Vector3(5, 5, 5), "res://src/EditorMaterials/MineralMaterial.tres");
		}
		public static StormworksMineral CreateDefault()
		{
			var obj = new StormworksMineral()
			{
				Transform = Transform3D.Identity,
				OreType = (int)OreTypes.Coal,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var element = new XElement("rock");
			element.Add(
				OreType != 0 ? new XAttribute("ore_type", OreType) : null
			);
			return element;
		}
		public static StormworksMineral LoadFromXML(XElement xml)
		{
			var newMineral = new StormworksMineral()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				OreType = (int?)xml.Attribute("ore_type") ?? 0
			};
			newMineral.BuildRepresentation();
			newMineral.PositionObject(xml.Element("transform"));
			return newMineral;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new MineralPropertyExtension(this)
			);
		}
	}
}