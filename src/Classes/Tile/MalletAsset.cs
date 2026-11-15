using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Static;

namespace Mallet.src.Classes.Tile
{
	public partial class MalletAsset : StormworksTileBase, ISelectable
	{
		public MalletAsset(string filePath, string serializationIdentifier) : base(serializationIdentifier)
		{
			Name = string.IsNullOrEmpty(filePath) ? serializationIdentifier : filePath.GetFile().GetBaseName();
			AssetFilePath = filePath;
		}
		public bool IsPacked { get; set; } = true; //TODO: Potentially place in constructor?
		public bool IsExposed { get; set; } = false;
		public bool Scalable { get; set; } = false;
		public bool Selectable { get; set; } = false;
		public bool Locked { get; set; } = false;
		public bool IsGenerated { get; set; } = false;
		public string AssetFilePath { get; set; }

		public event EventHandler LocalTransformChanged;
		public override void _Ready()
		{
			if (!IsPacked)
			{
				UnpackAsset(); //HACK: tries to unpack in asset editor but will throw error if "unpacked". technically, an asset is still packed in the asset editor..
			}
			if (!IsExposed && !IsGenerated)
			{
				BuildCollider();
			}
			else
			{
				ExposeAsset();
			}
		}
		/// <summary>
		/// Does not dissolve the asset but allows asset to be edited like tile, meant for use in asseteditorscene
		/// </summary>
		public void ExposeAsset()
		{
			var children = GetChildren().OfType<IStormworksLike>();
			foreach (var child in children)
			{
				child.BuildCollider();
			}
		}
		public void UnpackAsset() //TODO: potentially make this undoable? ALSO MAKE IT DESELECT ASSET!
		{
			var parentTile = (StormworksTileBase)GetParent();
			if (parentTile is not StormworksTileBase)
			{
				throw new Exception("Asset parent is not StormworksTileBase");
				//TODO: Window for this
			}

			var children = GetTree().GetNodesInGroup(SerializationIdentifier);
			foreach (IStormworksLike child in children)
			{
				var initialTransform = child.GlobalTransform;
				RemoveChild((Node)child);
				parentTile.AddStormworksObject(child);
				child.BuildCollider();
				child.GlobalTransform = initialTransform;
				child.AssetId = 0; 
			}


			var camera = GetViewport().GetCamera3D() as EditorCamera;
			camera.DeselectObject(this);
			parentTile.RemoveChild(this);
			QueueFree();

		}
		public void SerializeAsset()
		{
			var xDocument = SerializeToXML();
			xDocument.Root.Add(new XElement("MalletAssetName", Name));
			var stringDoc = IntermediateTileXMLConverter.ToStormworksRepresentation(xDocument);
			File.WriteAllText(AssetFilePath, stringDoc);
		}
		public static MalletAsset InitializeAsset(string filePath, StormworksTileBase tile = null, bool exposed = false)
		{
			string id;

			if (tile == null) { id = $"asset_{System.Guid.NewGuid():N}";} else { id = $"{tile.Name}_asset_{tile.AssetInstanceCounter}"; }

			var newAsset = new MalletAsset(filePath, id);
			newAsset.IsExposed = exposed;
			if (!File.Exists(filePath))
			{
				ExceptionDialog.Instance($"Asset failed to load. Saving beyond this point WILL result in the loss of any placed instance of this asset.", new FileNotFoundException(filePath));
				throw new FileNotFoundException(filePath);
			}
			var xDocument = IntermediateTileXMLConverter.FromStormworksRepresentation(filePath); //TODO: error handling
			newAsset.LoadFromXML(xDocument);
			return newAsset;
		}
		public static MalletAsset FromExistingObjects(List<IStormworksLike> objects, string filePath, StormworksTileBase tile)
		{
			string id;
			if (tile == null) { id = $"asset_{System.Guid.NewGuid():N}"; } else { id = $"{tile.Name}_asset_{tile.AssetInstanceCounter}"; }
			var newAsset = new MalletAsset(filePath, id);

			newAsset.IsGenerated = true;
			tile.AddChild(newAsset);

			newAsset.GlobalPosition = ProjectResourceResolver.GetAveragePosition(objects);

			foreach (IStormworksLike obj in objects)
			{
				var globalTransform = obj.GlobalTransform;
				obj.GetParent().RemoveChild((Node)obj);
				newAsset.AddStormworksObject(obj);
				obj.GlobalTransform = globalTransform;
			}

			return newAsset;
		}

		public void GroupChildren(StormworksTileBase tile)
		{
			foreach (IStormworksLike child in GetTree().GetNodesInGroup(SerializationIdentifier))
			{
				child.AssetId = tile.AssetInstanceCounter;
				child.AddToGroup(tile.SerializationIdentifier);
			}
		}
		public CollisionShape3D BuildCollider()
		{
			var bounds = ProjectResourceResolver.CalculateSpatialBounds(this);
			var collisionMesh = new BoxShape3D()
			{
				Size = bounds.Size
			};
			var area = new StaticBody3D()
			{
				Position = bounds.GetCenter()
			};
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
