using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Static;

namespace Mallet.src.AssetEditor
{
	public partial class MalletAsset : StormworksLoadable, ISelectable
	{
		public MalletAsset(string filePath, string serializationIdentifier) //TODO:: maybe refactor not use constructor
		{
			AssetFilePath = filePath;
			SerializationIdentifier = serializationIdentifier;
			InitializeAsset();
		}
		public bool IsSelectable { get; set; }
		public string AssetFilePath{get; set;}

		public event EventHandler LocalTransformChanged;
		public override void _Ready()
		{
		}
		public void SerializeAsset()
		{
			var stringDocument = IntermediateTileXMLConverter.ToStormworksRepresentation(SerializeToXML());
			var xDocument = XDocument.Parse(stringDocument); //HACK:: Refactor ToSWRep.
			xDocument.Root.Add(new XElement("MalletAssetName", Name));
			var fileStream = File.OpenWrite(AssetFilePath);
			xDocument.Save(fileStream);
			fileStream.Close();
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
				mergedBounds.Merge(bounds);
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

		public IPropertyMenuExtension GetMenuExtension()
		{
			return new DummyPropertyExtension();
		}
	}
}
