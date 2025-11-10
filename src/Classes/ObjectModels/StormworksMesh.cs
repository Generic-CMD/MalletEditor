using System;
using System.IO;
using System.Runtime.Intrinsics.Arm;
using System.Windows.Forms;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Exceptions.Converter;
using Mallet.src.Exceptions.Mesh;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksMesh : 
		MeshInstance3D,
		IStormworksLike<StormworksMesh>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "meshes";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = true;
		public StormworksLoadable LoadableContainer { get; set; }
		#endregion
		#region ISelectable Properties Implementation
		public bool IsSelectable { get; set; } = true;

		public event EventHandler LocalTransformChanged;
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		#endregion
		//StormworksMesh properties
		/// <summary>
		/// The rom-relative path for this mesh
		/// </summary>
		public string RomPath { get; set; }
		public StormworksPhys ChildPhysicsObject { get; private set; }
		private StormworksMesh(string romPath)
		{
			RomPath = romPath;
		}
		public XElement SerializeToXML()
		{
			return new XElement("mesh",
				new XAttribute("id", Name),
				ParentId != null ? new XAttribute("parent_id", ParentId) : null,
				SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)SeasonalFlag) : null,
				new XAttribute("file_name", RomPath)
			);
		}
		private string GetGlobalPath()
		{
			return ProjectResourceResolver.ResolveRomPath(RomPath) ?? throw new LoadMeshException("Mesh path points to an invalid resource!");
		}
		public void LoadMesh()
		{
			try
			{
				var globalPath = GetGlobalPath();
				Mesh = StormworksMeshConverter.FromFile(globalPath);
            }
			catch (Exception ConvertMeshException)
			{
				if (ConvertMeshException is CorruptFormatException)
				{
					throw new LoadMeshException("The provided mesh file is corrupt.");
				}
				else if (ConvertMeshException is IncorrectFormatException)
				{
					throw new LoadMeshException("The provided file is not a mesh.");
				}
			}
		}
		/// <summary>
		/// Creates the mesh from a <paramref name="meshXML"/> element
		/// </summary>
		/// <param name="meshXML"></param>
		/// <returns>The created StormworksMesh</returns>
		/// <exception cref="LoadMeshException"></exception>
		public static StormworksMesh LoadFromXML(XElement meshXML)
		{
			ArgumentNullException.ThrowIfNull(meshXML, nameof(meshXML));

			var meshIdAttribute = meshXML.Attribute("id");
			var id = meshIdAttribute?.Value ?? null;

			var pathAttribute = meshXML.Attribute("file_name");
			string path = pathAttribute?.Value ?? throw new LoadMeshException("Mesh does not have a path attribute!");

			var parentIdElement = meshXML.Attribute("parent_id");
			string parentId = parentIdElement?.Value ?? null;

			var seasonalFlagAttribute = meshXML.Attribute("seasonal_flags");
			var seasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

			XElement transformElement = meshXML.Element("transform");
			var transform = StormworksTransformConverter.FromTransformElement(transformElement);

			var globalPath = ProjectResourceResolver.ResolveRomPath(path) ?? throw new LoadMeshException("Mesh path points to an invalid resource!");

			StormworksMesh mesh = new StormworksMesh(globalPath)
			{
				Id = id,
				ParentId = parentId,
				SeasonalFlag = seasonalFlag,
				Transform = transform
			};
			mesh.LoadMesh();
			return mesh;
		}
		/// <summary>
		/// Creates a mesh using the specified <paramref name="romPath"/>
		/// </summary>
		/// <param name="romPath"></param>
		/// <returns></returns>
		/// <exception cref="LoadMeshException"></exception>
		public static StormworksMesh CreateFromMesh(string romPath)
		{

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
		public CollisionShape3D BuildCollider()
		{
			StaticBody3D StaticBody3D = new();
			CollisionShape3D MeshCollider = new();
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
	


	