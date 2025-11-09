using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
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

	public partial class StormworksScreen : MeshInstance3D, IStormworksLike<StormworksScreen>, ISelectable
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
				Width = (float)xml.Attribute("width"),
				Height = (float)xml.Attribute("height"),
				ResolutionX = (int)xml.Attribute("resolution_x"),
				ResolutionY = (int)xml.Attribute("resolution_y"),
				BackgroundColor = new Color((float)colorElement.Attribute("x"),(float)colorElement.Attribute("y"), (float)colorElement.Attribute("z"))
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
			throw new NotImplementedException();
		}

		public XElement SerializeToXML()
		{
			throw new NotImplementedException();
		}
	}
}
