using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Resources;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Exceptions.Converter;
using Mallet.src.Exceptions.Mesh;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	/// <summary>
	/// Represents a Stormworks Mesh. Instance with static methods.
	/// </summary>
	public partial class StormworksMesh : 
		MeshInstance3D,
		IStormworksLike,
		IStormworksLoadable<StormworksMesh>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "meshes";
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
		/// <summary>
		/// The rom-relative path for this mesh
		/// </summary>
		public string RomPath { get; private set; }
		public StormworksPhys ChildPhysicsObject { get; private set; }
		/// <summary>
		/// Private constructor for StormworksMesh.
		/// Use static methods to instance publicly.
		/// </summary>
		private StormworksMesh(string romPath, Mesh mesh) 
		{
			Mesh = mesh;
			RomPath = romPath;
			SetNotifyLocalTransform(true);
			AddToGroup(ElementType);
		}
		public XElement SerializeToXML()
		{
			return new XElement("mesh",
				new XAttribute("file_name", RomPath)
			);
		}
		private static string GetGlobalPath(string path)
		{
			GD.Print(path);
			return ProjectResourceResolver.ResolveRomPath(path) ?? throw new LoadMeshException("Mesh path points to an invalid resource!");
		}
		/// <summary>
		/// Loads a mesh using the specified <paramref name="romPath"/>
		/// </summary>
		/// <param name="romPath"></param>
		/// <exception cref="LoadMeshException"></exception>
		public void LoadMesh(string romPath)
		{
			var globalPath = GetGlobalPath(romPath);
			Mesh = StormworksResourceServer.GetMesh(globalPath);
			RomPath = romPath;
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
			string romPath = pathAttribute?.Value ?? throw new LoadMeshException("Mesh has no valid path attribute!");

			var parentIdElement = meshXML.Attribute("parent_id");
			string parentId = parentIdElement?.Value ?? null;

			var seasonalFlagAttribute = meshXML.Attribute("seasonal_flags");
			var seasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

			XElement transformElement = meshXML.Element("transform");
			var transform = StormworksTransformConverter.FromTransformElement(transformElement);

			var mesh = StormworksMeshConverter.FromFile(GetGlobalPath(romPath));

			var stormworksMesh = new StormworksMesh(romPath,mesh)
			{
				Id = id,
				ParentId = parentId,
				SeasonalFlag = seasonalFlag,
				Transform = transform
			};
			return stormworksMesh;
		}
		/// <summary>
		/// Creates a mesh using the specified <paramref name="romPath"/>
		/// </summary>
		/// <param name="romPath"></param>
		/// <returns></returns>
		/// <exception cref="LoadMeshException"></exception>
		public static StormworksMesh CreateFromMesh(string romPath)
		{
			var mesh = StormworksMeshConverter.FromFile(GetGlobalPath(romPath));
			var stormworksMesh = new StormworksMesh(romPath, mesh);
			return stormworksMesh;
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
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new StormworksPropertyExtension(this),
				new MeshPropertyExtension(this)
			);
		}
	}
}
	


	