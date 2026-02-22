using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;
using Mallet.src.Enum;
using System;
using System.Xml.Linq;
namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksFire :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksFire>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "fires";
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
		public float Magnitude { get; set; }
		public float Size { get; set; }
		public StormworksFire()
		{
			AddToGroup(ElementType);
		}
		private void BuildRepresentation()
		{
			Mesh = CreateObjectRepresentitive(new Vector3(Size, Magnitude, Size), "res://src/EditorMaterials/FireMaterial.tres");
		}
		public static StormworksFire CreateDefault()
		{
			var obj = new StormworksFire()
			{
				Transform = Transform3D.Identity,
				Magnitude = 1f,
				Size = 1f,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var fireElement = new XElement("fire");
			fireElement.Add(
				Magnitude != 0 ? new XAttribute("magnitude", Magnitude) : null,
				Size != 0 ? new XAttribute("Size", Size) : null
			);
			return fireElement;
		}
		public static StormworksFire LoadFromXML(XElement xml)
		{
			var newFire = new StormworksFire()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				Magnitude = (float?)xml.Attribute("magnitude") ?? 0f,
				Size = (float?)xml.Attribute("size") ?? 0f,
			};
			newFire.BuildRepresentation();
			return newFire;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new FirePropertyExtension(this)
			);
		}
	}
}