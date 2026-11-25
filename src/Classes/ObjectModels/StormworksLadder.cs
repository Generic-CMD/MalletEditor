using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;
namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksLadder :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksLadder>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementGroup { get; } = "ladders";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = false;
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
		public float Height { get; set; }
		private void BuildRepresentation()
		{
			Mesh = CreateObjectRepresentitive(new Vector3(1, Height, 0.5f), "res://src/EditorMaterials/LadderMaterial.tres");
			var arrow = new MeshInstance3D();
			arrow.Mesh = GD.Load<Mesh>("res://objects/newarrow.tres");
			AddChild(arrow);
			arrow.Position = new Vector3(0,Height/2 + 0.5f ,0f);
			// arrow.Scale = new Vector3(1f, 1f, 1f);
			arrow.MaterialOverride = GD.Load<Material>("res://src/EditorMaterials/LadderMaterial.tres");
		}
		public static StormworksLadder CreateDefault()
		{
			var obj = new StormworksLadder()
			{
				Transform = Transform3D.Identity,
				Height = 1f,
			};
			obj.BuildRepresentation();
			obj.AdjustLadderPosition(0f);
			return obj;
		}
		public XElement SerializeToXML()
		{
			var editedTransform = Transform;
			editedTransform.Origin = new Vector3(Position.X, Position.Y - (Height / 2), Position.Z);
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
				Height = (float?)xml.Attribute("height") ?? 0f
			};
			newLadder.BuildRepresentation();
			newLadder.PositionObject(xml.Element("transform"));
			newLadder.AdjustLadderPosition(0f);
			return newLadder;
		}
		public void AdjustLadderPosition(float oldHeight)
		{
			Position = new Vector3(Position.X, (Position.Y - oldHeight / 2) + Height / 2, Position.Z);
			BuildRepresentation();
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new StormworksPropertyExtension(this),
				new LadderPropertyExtension(this)
			);
		}
	}
}