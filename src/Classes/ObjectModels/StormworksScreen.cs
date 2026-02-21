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
using static Mallet.src.Classes.ObjectModels.StormworksInteractable;

namespace Mallet.src.Classes.ObjectModels
{

	public partial class StormworksScreen : 
		GenericStormworksObject, 
		IStormworksLike,
		IStormworksLoadable<StormworksScreen>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "lights_omni";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = true;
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
		//StormworksScreen properties
		public float Width { get; set; }
		public float Height { get; set; }
		public int ResolutionX { get; set; }
		public int ResolutionY { get; set; }
		public Color BackgroundColor { get; set; }


		public static StormworksScreen LoadFromXML(XElement xml)
		{
			var colorElement = xml.Element("background_color");
			var screen = new StormworksScreen()
			{
				Width = (float?)xml.Attribute("width") ?? 0f,
				Height = (float?)xml.Attribute("height") ?? 0f,
				ResolutionX = (int?)xml.Attribute("resolution_x") ?? 0,
				ResolutionY = (int?)xml.Attribute("resolution_y") ?? 0,
				BackgroundColor = new Color((float?)colorElement.Attribute("x") ?? 0f,(float?)colorElement.Attribute("y") ?? 0f, (float?)colorElement.Attribute("z") ?? 0f)
			};
			screen.Mesh = CreateObjectRepresentitive(new Vector3(screen.Width, screen.Height, 1), "res://src/EditorMaterials/ScreenMaterial.tres");
			return screen;
		}


		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new ScreenPropertyExtension(this)
			);
		}

		public XElement SerializeToXML()
		{
			var element = new XElement("screen");
			var colorElement = new XElement("background_color");
			colorElement.Add(
				BackgroundColor.R != 0 ? new XAttribute("x",BackgroundColor.R) : null,
				BackgroundColor.G != 0 ? new XAttribute("y", BackgroundColor.G) : null,
				BackgroundColor.B != 0 ? new XAttribute("z", BackgroundColor.B) : null
			);

			element.Add(
				Width != 0 ? new XAttribute("width", Width) : null, 
				Height != 0 ? new XAttribute("height", Height) : null,
				ResolutionX != 0 ? new XAttribute("resolution_x", ResolutionX) : null,
				ResolutionY != 0 ? new XAttribute("resolution_y", ResolutionY) : null,
				colorElement
			);
			return element;
		}
	}
}
