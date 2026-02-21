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
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksLadder :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksLadder>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "meshes";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = false;
		public StormworksTileBase TileContainer { get; set; }
		public bool IsInAsset { get; set; }
		public string AssetName { get; set; }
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
		private StormworksLadder()
		{
			AddToGroup(ElementType);
		}
		//StormworksLadder
		public float Height { get; set; }
		public XElement SerializeToXML()
		{
			var editedTransform = Transform;
			editedTransform.Origin = new Vector3(Position.X,Position.Y - (Height / 2), Position.Z);
			var transformElement = StormworksTransformConverter.ToTransformElement(editedTransform);
			var element = new XElement("ladder");
			element.Add(
				Height != 0 ? new XAttribute("height", Height) : null,
				transformElement
			);
			return element;
		}
		
		public static StormworksLadder LoadFromXML(XElement xml)
		{
			var newLadder = new StormworksLadder()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				Height = (float?)xml.Attribute("height") ?? 0f
			};
			newLadder.Mesh = CreateObjectRepresentitive(new Vector3(1, newLadder.Height, 0.5f), "res://src/EditorMaterials/LadderMaterial.tres");
			newLadder.PositionObject(xml.Element("transform"));
			newLadder.AdjustLadderPosition(0f);
			//^the ladder in game starts from the position , then scales up. however, without this adjustment, the ladder representative is placed at the center of this position.
			return newLadder;
		}
		public void AdjustLadderPosition(float oldHeight) //HACK: there is probably a better way to do this, but sick and brainfog
		{
			Position = new Vector3(Position.X,(Position.Y - oldHeight / 2) + Height / 2,Position.Z);
			Mesh = CreateObjectRepresentitive(new Vector3(1, Height, 0.5f), "res://src/EditorMaterials/LadderMaterial.tres");
			//^the ladder in game starts from the position , then scales up. however, without this adjustment, the ladder representative is placed at the center of this position.
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new LadderPropertyExtension(this)
			);
		}
	}
}
