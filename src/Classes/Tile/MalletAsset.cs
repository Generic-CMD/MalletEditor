using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using Mallet.src.Static;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Mallet.src.Classes.Tile
{
	public partial class MalletAsset : StormworksTileBase, ISelectable
	{
		public MalletAsset(string filePath, string serializationIdentifier) : base(serializationIdentifier) //TODO: maybe refactor not use constructor
		{
			Name = filePath.GetFile().GetBaseName();  //todo: maybe could be better
			AssetFilePath = filePath;
		}
		public bool IsPacked { get; set; } = true; //TODO: Potentially place in constructor?
		public bool Scalable { get; set; } = false;
		public bool Selectable { get; set; } = true;
		public bool Locked { get; set; } = false;
		public string AssetFilePath { get; set; }

		public event EventHandler LocalTransformChanged;
		public override void _Ready()
		{
			if (!IsPacked)
			{
				UnpackAsset(); //HACK: tries to unpack in asset editor but will throw error if "unpacked". technically, an asset is still packed in the asset editor..
			}
		}
		public void UnpackAsset() //TODO: potentially make this undoable? ALSO MAKE IT DESELECT ASSET!
		{
			var parentTile = GetParent();
			if (parentTile is not StormworksTile)
			{
				throw new Exception("Asset parent is not StormworksTile");
				//TODO: Window for this
			}

			var children = GetChildren();
			foreach (var child in children)
			{
				var nodeChild = child as Node3D;
				if (nodeChild is ISelectable selectableChild)
				{
					var initialTransform = nodeChild.GlobalTransform;
					selectableChild.BuildCollider();
					RemoveChild(child);
					parentTile.AddChild(child);
					nodeChild.GlobalTransform = initialTransform;
				}
			}
		}
		public void SerializeAsset()
		{
			var xDocument = SerializeToXML();
			xDocument.Root.Add(new XElement("MalletAssetName", Name));
			var stringDoc = IntermediateTileXMLConverter.ToStormworksRepresentation(xDocument);
			File.WriteAllText(AssetFilePath, stringDoc);
		}
		public static MalletAsset InitializeAsset(string filePath) 
		{
			var newAsset = new MalletAsset(filePath,EditorState.AssetInstanceCounter.ToString());
			if (!File.Exists(filePath))
			{
				new UserActionWindows.AcceptWindow($"Asset at path {filePath} failed to load. Saving beyond this point WILL result in the loss of any placed instance of this asset.");
				throw new FileNotFoundException(filePath);
			}
			var xDocument = IntermediateTileXMLConverter.FromStormworksRepresentation(filePath); //TODO: error handling
			newAsset.LoadFromXML(xDocument);
			newAsset.BuildCollider();
			return newAsset;
		}

		public void GroupChildren(StormworksTileBase tile)
		{
			foreach (IStormworksLike child in GetTree().GetNodesInGroup(SerializationIdentifier))
			{ 
				var node = child as Node3D;
				child.AssetId = EditorState.AssetInstanceCounter;
				node.AddToGroup(tile.SerializationIdentifier);
			}
		}
		public CollisionShape3D BuildCollider()
		{
			Aabb mergedBounds = new Aabb();
			var children = GetChildren();
			var stormworksChildren = children.OfType<Node3D>().ToList();
			foreach (var child in stormworksChildren)
			{
				Aabb bounds = ProjectResourceResolver.CalculateSpatialBounds(child);
				mergedBounds = mergedBounds.Merge(bounds);
			}

			var collisionMesh = new BoxShape3D()
			{
				Size = mergedBounds.Size
			};
			var area = new StaticBody3D();
			var collisionObject = new CollisionShape3D()
			{
				Shape = collisionMesh
			};
			AddChild(area);
			area.AddChild(collisionObject);
			return collisionObject;
		}

		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new AssetPropertyExtension(this)
			);
		}
	}
}
