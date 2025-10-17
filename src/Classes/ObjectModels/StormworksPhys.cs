using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Singletons;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksPhys : MeshInstance3D, IStormworksLike, ISelectable
	{
		public string ParentID { get; set; }
		public string ElementType { get; } = "physics_meshes";
		public bool DefaultTransformSerialization { get; } = true;
		public string RomPath { get; set; }
		public bool IsSelectable { get; set; } = false;
        public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
        public StormworksLoadable LoadableContainer { get; set; }
        public event EventHandler LocalTransformChanged;
        public override void _Ready()
		{
			AddToGroup(ElementType);
		}
		public CollisionShape3D BuildCollider()
		{
			StaticBody3D StaticBody3D = new StaticBody3D();
			CollisionShape3D MeshCollider = new CollisionShape3D();
			MeshCollider.Shape = Mesh.CreateTrimeshShape();
			AddChild(StaticBody3D);
			StaticBody3D.AddChild(MeshCollider);
			return MeshCollider;
		}
		public void LoadFromFile(string filepath)
		{
			ArgumentNullException.ThrowIfNull(filepath, nameof(filepath));
			Mesh = StormworksPhysConverter.FromFile(filepath);
			Name = filepath.GetFile();
		}
		private bool IsParentedToTile()
		{
			Node parent = GetParent();
			if (parent is StormworksTile)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
		public void LoadFromXML(XElement element)
		{
  
			ArgumentNullException.ThrowIfNull(element, nameof(element));

			//TODO: ERROR HANDLING FOR INVALID ATTRIBUTES
			XAttribute meshIdAttribute = element.Attribute("id");
			Name = meshIdAttribute.Value;

			XAttribute pathAttribute = element.Attribute("file_name");
			RomPath = pathAttribute.Value;

			XAttribute parent_id = element.Attribute("parent_id");
			ParentID = parent_id?.Value ?? null;


			XAttribute seasonalFlagAttribute = element.Attribute("seasonal_flags");
			SeasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

			LoadFromFile($"{EditorPreferences.StormworksSteamDirectory}/rom/{RomPath}");

			//Only set the transform if this physics isnt attached to anything.
			if (IsParentedToTile())
			{
				XElement transformElement = element.Element("transform");
				Transform = StormworksTransformConverter.FromTransformElement(transformElement);
			}
			Visible = false;
		}
		public XElement SerializeToXML()
		{
			return new XElement("physics_mesh",
				new XAttribute("id", Name),
				ParentID != null ? new XAttribute("parent_id", ParentID) : null,
				SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)SeasonalFlag) : null,
				new XAttribute("file_name", RomPath)
			);
		}
		public IPropertyMenuExtension GetMenuExtension()
		{
			return new DummyPropertyExtension();
		}
	}
}
