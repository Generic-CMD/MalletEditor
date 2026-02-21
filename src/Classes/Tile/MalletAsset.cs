using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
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
			InitializeAsset();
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
		public void InitializeAsset() //TODO: When added into the main editor, needs to add every child to the tile nodegroup
		{
			GD.Print(AssetFilePath);
			var xDocument = IntermediateTileXMLConverter.FromStormworksRepresentation(AssetFilePath);
			LoadFromXML(xDocument);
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
