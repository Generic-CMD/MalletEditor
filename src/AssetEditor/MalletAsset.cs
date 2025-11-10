using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Static;

namespace Mallet.src.AssetEditor
{
	public partial class MalletAsset : StormworksLoadable, ISelectable
	{
		public MalletAsset(string filePath, string serializationIdentifier) : base(serializationIdentifier,false) //TODO: maybe refactor not use constructor
		{
			AssetFilePath = filePath;
			InitializeAsset();
		}
		public bool IsPacked { get; set; } = true; //TODO: Potentially place in constructor?
		public bool IsSelectable { get; set; }
		public string AssetFilePath{get; set;}

		public event EventHandler LocalTransformChanged;
		public override void _Ready()
		{
			if (!IsPacked)
			{
				UnpackAsset(); //HACK: tries to unpack in asset editor but will throw error if "unpacked". technically, an asset is still packed in the asset editor..
			}
		}
		public void UnpackAsset() //TODO: potentially make this undoable? 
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
				if (child is ISelectable selectableChild)
				{
					selectableChild.BuildCollider();
					RemoveChild(child);
					parentTile.AddChild(child);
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
		public void InitializeAsset()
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
			var area = new Area3D();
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
				new DummyPropertyExtension()
			);
		}
	}
}
