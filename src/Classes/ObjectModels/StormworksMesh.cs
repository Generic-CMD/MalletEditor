using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Exceptions.Converter;
using Mallet.src.Exceptions.Mesh;
using Mallet.src.Singletons;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksMesh : MeshInstance3D, IStormworksLike, ISelectable
	{
		public event EventHandler LocalTransformChanged;
		public string RomPath { get; set; }
		public StormworksPhys ChildPhysicsObject { get; private set; }
		public string ParentID { get; set; }
		public bool HasPhys { get; private set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public string ElementType { get; } = "meshes";
		public bool DefaultTransformSerialization { get; } = true;
		public bool IsSelectable { get; set; } = true;
		public StormworksMesh()
		{
			AddToGroup(ElementType);
			SetNotifyLocalTransform(true);
		}
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		public XElement SerializeToXML()
		{
			return new XElement("mesh",
				new XAttribute("id", Name),
				ParentID != null ? new XAttribute("parent_id", ParentID) : null,
				SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)SeasonalFlag) : null,
				new XAttribute("file_name", RomPath)
			);
		}
		//Note: responsibility of path resolving now falls on the caller.
		public void LoadMesh(string filePath)
		{
			try
			{
				//TODO: GlobalizePath???
				Mesh = StormworksMeshConverter.FromFile(ProjectSettings.GlobalizePath(filePath));
			}
			catch (Exception ConvertMeshException)
			{
				if (ConvertMeshException is CorruptFormatException)
				{
					throw new LoadMeshException(filePath,"The provided mesh file is corrupt.");
				}
				else if (ConvertMeshException is IncorrectFormatException)
				{
					throw new LoadMeshException(filePath, "The provided file is not a mesh.");
				}
			}
		}
		public void LoadFromXML(XElement meshXML)
		{

			ArgumentNullException.ThrowIfNull(meshXML, nameof(meshXML));

			XAttribute meshIdAttribute = meshXML.Attribute("id");
			Name = meshIdAttribute.Value;

			XAttribute pathAttribute = meshXML.Attribute("file_name");
			RomPath = pathAttribute.Value;

			XAttribute parent_id = meshXML.Attribute("parent_id");
			ParentID = parent_id?.Value ?? null;


			XAttribute seasonalFlagAttribute = meshXML.Attribute("seasonal_flags");
			SeasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);
  
			LoadMesh($"{EditorPreferences.StormworksSteamDirectory}/rom/{RomPath}");

			XElement transformElement = meshXML.Element("transform");
			Transform = StormworksTransformConverter.FromTransformElement(transformElement);
		}
		/// <summary>
		/// Gets the parented StormworksPhys or Null if there isn't one.
		/// </summary>
		/// <returns>StormworksPhys | Null</returns>
		public StormworksPhys GetAttachedPhys()
		{
			foreach (Node potentialPhys in GetChildren())
			{
				if (potentialPhys is StormworksPhys phys)
				{
					return phys;
				}
			}
			return null;
		}
		//TODO: Rename to GetCollider() and make that the functionality in ISelectable
		public CollisionShape3D CreateCollider()
		{
			StaticBody3D StaticBody3D = new StaticBody3D();
			CollisionShape3D MeshCollider = new CollisionShape3D();
			MeshCollider.Shape = Mesh.CreateTrimeshShape();
			AddChild(StaticBody3D);
			StaticBody3D.AddChild(MeshCollider);
			return MeshCollider;
		}
		public IPropertyMenuExtension GetMenuExtension()
		{
			return new MeshPropertyExtension(this);
		}
	}
}
	


	