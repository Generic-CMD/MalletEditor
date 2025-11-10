using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Enum;
using static Mallet.src.Classes.ObjectModels.StormworksInteractable;

namespace Mallet.src.Classes.ObjectModels
{
	internal partial class ObjectRepresentitive : BoxMesh
	{
		internal ObjectRepresentitive(Vector3 size)
		{
			Size = size;
			Material = GD.Load<StandardMaterial3D>("res://src/EditorMaterials/ScreenMaterial.tres");
		}
	}

	public partial class StormworksScreen : 
		MeshInstance3D, 
		IStormworksLike,
		IStormworksLoadable<StormworksScreen>,
		ISelectable
	{		
		
		#region IStormworksLike Properties Implementation
		public string Id { get; set; }
		public string ParentId { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; }
		public string ElementType {get;} = "screens";
		public bool DefaultTransformSerialization { get; } = true;
		public StormworksLoadable LoadableContainer { get; set; }


		#endregion

		#region ISelectable Properties Implementation
		public bool IsSelectable { get; set; }
		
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
			var _screen = new StormworksScreen()
			{
				Width = (float?)xml.Attribute("width") ?? 0f,
				Height = (float?)xml.Attribute("height") ?? 0f,
				ResolutionX = (int?)xml.Attribute("resolution_x") ?? 0,
				ResolutionY = (int?)xml.Attribute("resolution_y") ?? 0,
				BackgroundColor = new Color((float?)colorElement.Attribute("x") ?? 0f,(float?)colorElement.Attribute("y") ?? 0f, (float?)colorElement.Attribute("z") ?? 0f)
			};
			_screen.CreateRepresentative(new Vector3(_screen.Width, _screen.Height, 1));
			return _screen;
		}

		public void CreateRepresentative(Vector3 size) //TODO: Indicate which way is front
		{
			Mesh = new ObjectRepresentitive(size);
		}
		public CollisionShape3D BuildCollider()
		{
			StaticBody3D staticBody = new();
			CollisionShape3D collider = new();
			collider.Shape = Mesh.CreateTrimeshShape();
			staticBody.AddChild(collider);
			AddChild(staticBody);
			return collider;
		}

		public IPropertyMenuExtension GetMenuExtension()
		{
			return new ScreenPropertyExtension(this);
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
