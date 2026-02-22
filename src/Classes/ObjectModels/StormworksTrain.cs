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
	public partial class StormworksTrain :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksTrain>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "train_tracks";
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
		public StormworksTrain()
		{
			AddToGroup(ElementType);
		}
		public List<string> Links { get; set; }
		public float LinkAmount { get; set; }
		private void BuildRepresentation()
		{
			Mesh = CreateObjectRepresentitive(new Vector3(2, 2, 2), "res://src/EditorMaterials/TrackMaterial.tres");
		}
		public static StormworksTrain CreateDefault()
		{
			var obj = new StormworksTrain()
			{
				Transform = Transform3D.Identity,
				Links = new List<string>(),
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var element = new XElement("track");
			var linkElement = new XElement("links");
			foreach (var link in Links)
			{
				var specificLink = new XElement("link");
				specificLink.Add(new XAttribute("id", link));
				linkElement.Add(specificLink);
			}
			element.Add(new XAttribute("id", Id), linkElement);
			return element;
		}
		public static StormworksTrain LoadFromXML(XElement xml)
		{
			var newNode = new StormworksTrain()
			{
				Id = xml.Attribute("id")?.Value,
				ParentId = xml.Attribute("parent_id")?.Value,
				Links = xml.Element("links")?
							.Elements("link")
							.Select(e => e.Attribute("id")?.Value)
							.Where(id => id != null)
							.ToList()
						?? new List<string>()
			};
			newNode.BuildRepresentation();
			newNode.PositionObject(xml.Element("transform"));
			return newNode;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new TrainPropertyExtension(this)
			);
		}
	}
}