using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Exceptions.Converter;
using Mallet.src.Exceptions.Mesh;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksPhys : 
		MeshInstance3D,
		IStormworksLike,
		IStormworksLoadable<StormworksPhys>,
		ISelectable
	{
		#region IStormworksLike Property Implementation
		public string Id { get; set; }
		public string ParentId { get; set; }
		public string ElementType { get; } = "physics_meshes";
		public bool DefaultTransformSerialization { get; } = true;
		public string RomPath { get; set; }
		public StormworksLoadable LoadableContainer { get; set; }
		public bool IsInAsset { get; set; }
		public string AssetName { get; set; }
		#endregion
		#region ISelectable Property Implementation
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool IsSelectable { get; set; } = false;
        public event EventHandler LocalTransformChanged;
		#endregion
		//StormworksPhys should be instanced using the static methods to guarantee it's validity.
		private StormworksPhys(string romPath, Mesh mesh)
		{
			RomPath = romPath;
			Mesh = mesh;
			Visible = false;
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
		private static string GetGlobalPath(string path)
		{
			return ProjectResourceResolver.ResolveRomPath(path) ?? throw new LoadMeshException("Mesh path points to an invalid resource!");
		}
		/// <summary>
		/// Loads a physics mesh using the specified <paramref name="romPath"/>
		/// </summary>
		/// <param name="romPath"></param>
		/// <exception cref="LoadMeshException"></exception>
		public void LoadMesh(string romPath)
		{
			try
			{
				var path = GetGlobalPath(romPath);
				Mesh = StormworksPhysConverter.FromFile(path);
				RomPath = romPath;
			}
			catch (Exception LoadException)
			{
				if (LoadException is CorruptFormatException)
				{
					throw new Exception("The provided phys file is corrupt.");
				}
				else if (LoadException is IncorrectFormatException)
				{
					throw new LoadMeshException("The provided file is not a phys");
				}
			}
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
		/// <summary>
		/// Creates a StormworksPhys from the XElement.
		/// </summary>
		/// <remarks>
		/// Note: If this phys is parented it's transform will have to be cleared by the caller.
		/// </remarks>
		/// <param name="xml"></param>
		/// <returns></returns>
		/// <exception cref="LoadMeshException"></exception>
		public static StormworksPhys LoadFromXML(XElement xml)
		{
			ArgumentNullException.ThrowIfNull(xml, nameof(xml));

			var idAttribute = xml.Attribute("id");
			var id = idAttribute?.Value ?? null;

			var pathAttribute = xml.Attribute("file_name");
			//TODO: MESH EXCEPTIONS
			string romPath = pathAttribute?.Value ?? throw new LoadMeshException("Mesh does not have a path attribute!");

			var parentIdElement = xml.Attribute("parent_id");
			string parentId = parentIdElement?.Value ?? null;

			var seasonalFlagAttribute = xml.Attribute("seasonal_flags");
			var seasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

			XElement transformElement = xml.Element("transform");
			var transform = StormworksTransformConverter.FromTransformElement(transformElement);

			var mesh = StormworksPhysConverter.FromFile(GetGlobalPath(romPath));

			var stormworksMesh = new StormworksPhys(romPath,mesh)
			{
				Id = id,
				SeasonalFlag = seasonalFlag,
				ParentId = parentId,
				Transform = transform
			};
			return stormworksMesh;
		}
		/// <summary>
		/// Creates a StormworksPhys from the specified <paramref name="romPath"/>
		/// </summary>
		/// <exception cref="LoadMeshException"></exception>
		/// <returns><see cref="StormworksPhys"/></returns>
		public static StormworksPhys LoadFromMesh(string romPath)
		{
			var mesh = StormworksPhysConverter.FromFile(GetGlobalPath(romPath));
			var stormworksMesh = new StormworksPhys(romPath,mesh);
			return stormworksMesh;
		}
		public XElement SerializeToXML()
		{
			return new XElement("physics_mesh",
				new XAttribute("file_name", RomPath)
			);
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new DummyPropertyExtension()
			);
		}
	}
}
