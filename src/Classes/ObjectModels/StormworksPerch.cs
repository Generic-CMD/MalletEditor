using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;
using Mallet.src.Enum;
namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksPerch :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksPerch>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "perches";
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
		public StormworksPerch()
		{
			AddToGroup(ElementType);
		}
		private void BuildRepresentation()
		{
			Mesh = CreateObjectRepresentitive(new Vector3(1, 1, 1), "res://src/EditorMaterials/PerchMaterial.tres");
		}
		public static StormworksPerch CreateDefault()
		{
			var obj = new StormworksPerch()
			{
				Transform = Transform3D.Identity,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public static StormworksPerch LoadFromXML(XElement xml)
		{
			var perch = new StormworksPerch()
			{
				Id = xml.Attribute("id")?.Value,
				ParentId = xml?.Attribute("parent_id")?.Value
			};
			perch.BuildRepresentation();
			perch.PositionObject(xml.Element("transform"));
			return perch;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new PerchPropertyExtension(this)
			);
		}
		public XElement SerializeToXML()
		{
			return new XElement("perch");
		}
	}
}