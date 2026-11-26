using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;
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
		// these two are different in that asset ID is a unique identifier for a specific instansiated asset, while asset name is a general identifier for what asset is being instanstiated
		public int AssetId { get; set; } 
		public string AssetName { get; set; }
		public event EventHandler LocalTransformChanged;
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		public override void _Ready()
		{
			SetNotifyLocalTransform(true);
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
			StormworksTileBase parentTile;
			try
			{ 
				parentTile = (StormworksTileBase)GetParent();		
				var children = GetTree().GetNodesInGroup(SerializationIdentifier);
				foreach (IStormworksLike child in children)
				{
					child.AssetId = 0;
					if (child is StormworksPhys && ((Node)child).GetParent() is StormworksMesh) continue;
					var initialTransform = child.GlobalTransform;
					RemoveChild((Node)child);
					parentTile.AddStormworksObject(child);
					child.BuildCollider();
					child.GlobalTransform = initialTransform;
				}

				var camera = GetViewport().GetCamera3D() as EditorCamera;
				camera.DeselectObject(this);
				parentTile.RemoveChild(this);
				QueueFree();
			}
			catch (Exception ex)
			{
				ExceptionDialog.Instance("Failed to unpack asset! Parent may not be a tile.", ex);
			}


		}
		public void SerializeAsset()
		{
			var xDocument = SerializeToXML();
			xDocument.Root.Add(new XElement("MalletAssetName", AssetName));
			var stringDoc = IntermediateTileXMLConverter.ToStormworksRepresentation(xDocument);
			File.WriteAllText(AssetFilePath, stringDoc);
		}
		public static MalletAsset InitializeAsset(string filePath, StormworksTileBase tile = null, bool exposed = false, int assetId = 0)
		{
			string id;
			
			if (tile == null) { id = $"asset_{System.Guid.NewGuid():N}";} else { id = $"{tile.Name}_asset_{assetId}"; }

			var newAsset = new MalletAsset(filePath, id);
			newAsset.IsExposed = exposed;
			newAsset.AssetId = assetId;
			if (!File.Exists(filePath))
			{
				ExceptionDialog.Instance($"Asset failed to load. Saving beyond this point WILL result in the loss of any placed instance of this asset.", new FileNotFoundException(filePath));
				throw new FileNotFoundException(filePath);
			}
			var xDocument = IntermediateTileXMLConverter.FromStormworksRepresentation(filePath); //TODO: error handling
			newAsset.LoadFromXML(xDocument);
			//HACK: line below should probably go somewhere else?
			newAsset.AssetName = xDocument.Element("definition").Element("MalletAssetName").Value;
			return newAsset;
		}
		public static MalletAsset FromExistingObjects(List<IStormworksLike> objects, string filePath, StormworksTileBase tile, int assetId)
		{
			string id;
			if (tile == null) { id = $"asset_{System.Guid.NewGuid():N}"; } else { id = $"{tile.Name}_asset_{assetId}"; }
			var newAsset = new MalletAsset(filePath, id);
			
			newAsset.IsGenerated = true;
			newAsset.AssetId = assetId;
			tile.AddChild(newAsset);

			var topLevel = objects.Where(o => !(o is StormworksPhys && ((Node)o).GetParent() is StormworksMesh)).ToList();

			newAsset.GlobalPosition = ProjectResourceResolver.GetAveragePosition(topLevel);

			foreach (IStormworksLike obj in topLevel)
			{
				var globalTransform = obj.GlobalTransform;
				obj.GetParent().RemoveChild((Node)obj);
				newAsset.AddStormworksObject(obj);
				obj.GlobalTransform = globalTransform;
			}

			return newAsset;
		}

		public void GroupChildren(StormworksTileBase tile, int assetId)
		{
			foreach (IStormworksLike child in GetTree().GetNodesInGroup(SerializationIdentifier))
			{
				child.AssetId = assetId;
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
