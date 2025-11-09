using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Exceptions.Mesh;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksPhys : 
		MeshInstance3D,
		IStormworksLike<StormworksPhys>, 
		ISelectable
	{
		public string Id { get; set; }
		public string ParentId { get; set; }
		public string ElementType { get; } = "physics_meshes";
		public bool DefaultTransformSerialization { get; } = true;
		public string RomPath { get; set; }
		public bool IsSelectable { get; set; } = false;
        public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
        public StormworksLoadable LoadableContainer { get; set; }
        public event EventHandler LocalTransformChanged;
		private StormworksPhys(string romPath)
		{
			RomPath = romPath;
		}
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
		private string GetGlobalPath()
		{
			return ProjectResourceResolver.ResolveRomPath(RomPath) ?? throw new LoadMeshException("Mesh path points to an invalid resource!");
		}
		public void LoadFromFile()
		{
			var path = GetGlobalPath();
			Mesh = StormworksPhysConverter.FromFile(path);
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
		public static StormworksPhys LoadFromXML(XElement xml, bool isParented = false)
		{
			ArgumentNullException.ThrowIfNull(xml, nameof(xml));

			var idAttribute = xml.Attribute("id");
			var id = idAttribute?.Value ?? null;

			var pathAttribute = xml.Attribute("file_name");
			//TODO: MESH EXCEPTIONS
			string path = pathAttribute?.Value ?? throw new LoadMeshException("Mesh does not have a path attribute!");

			var parentIdElement = xml.Attribute("parent_id");
			string parentId = parentIdElement?.Value ?? null;

			var seasonalFlagAttribute = xml.Attribute("seasonal_flags");
			var seasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

			XElement transformElement = xml.Element("transform");
			var transform = StormworksTransformConverter.FromTransformElement(transformElement);
			var mesh = new StormworksPhys(path)
			{
				Id = id,
				SeasonalFlag = seasonalFlag,
				ParentId = parentId,
			};
			mesh.LoadFromFile();
			if (!isParented)
			{
				mesh.Transform = transform;
			}
			return mesh;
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
			ParentId = parent_id?.Value ?? null;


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
				ParentId != null ? new XAttribute("parent_id", ParentId) : null,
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
