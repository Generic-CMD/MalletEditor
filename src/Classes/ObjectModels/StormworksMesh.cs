using System;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Resources;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;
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
		public string ElementGroup { get; } = "meshes";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = true;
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
		/// <summary>
		/// The rom-relative path for this mesh
		/// </summary>
		public string RomPath { get; private set; }
		/// <summary>
		/// <c>True</c> if the mesh is terrain.
		/// </summary>
		public bool IsTerrain { get; set; } = false;
		/// <summary>
		/// Private constructor for StormworksMesh.
		/// Use static methods to instance publicly.
		/// </summary>
		private StormworksMesh(string romPath, Mesh mesh)
		{
			Mesh = mesh;
			RomPath = romPath;
			SetNotifyLocalTransform(true);
		}
		public XElement SerializeToXML()
		{
			return new XElement("mesh",
				new XAttribute("file_name", RomPath)
			);
		}
		private static string GetGlobalPath(string path,XElement element = null) //HACK: i guess this is a bit messy but i'd like to implement the convenience of knowing what tile a broken mesh path is in. sue me..- waflfr
		{
			GD.Print(path);
			var fileinfo = $"Not Found";
			if (element is not null)
			{
				var file = element.Document?.Annotation<string>();
				int line = ((IXmlLineInfo)element).LineNumber;
				fileinfo = $"{file} @ Line {line}";
			}
			return ProjectResourceResolver.ResolveGlobalPath(path) ?? throw new LoadMeshException($"Mesh path points to an invalid resource!\nPath: ({path}) in {fileinfo}");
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

			var pathAttribute = meshXML.Attribute("file_name");
			string romPath = pathAttribute?.Value ?? throw new LoadMeshException("Mesh has no valid path attribute!");

			XElement transformElement = meshXML.Element("transform");
			var transform = StormworksTransformConverter.FromTransformElement(transformElement);

			var mesh = StormworksResourceServer.GetMesh(GetGlobalPath(romPath, meshXML));

			var stormworksMesh = new StormworksMesh(romPath, mesh)
			{
				Transform = transform
			};

			//Clipboard only gives the xml element
			if (meshXML.Parent is not null)
			{
				if (meshXML.Parent.Elements().ToList().IndexOf(meshXML) == 0) stormworksMesh.IsTerrain = true;
			}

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
			var mesh = StormworksResourceServer.GetMesh(GetGlobalPath(romPath));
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



