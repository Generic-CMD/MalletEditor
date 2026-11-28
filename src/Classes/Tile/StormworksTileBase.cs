using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Exceptions.Tile;
using Mallet.src.Extensions;

namespace Mallet.src.Classes.Tile
{
	/// <summary>
	/// An Abstract class used to represent a tile-like object which is loaded from XML.
	/// Primarily used for MalletAsset and StormworksTile.
	/// </summary>
	public abstract partial class StormworksTileBase : Node3D
	{
		/// <summary>
		/// Used to identify objects that are to be serialized with this tile.
		/// </summary>
		public string SerializationIdentifier { get; protected set; }
		Dictionary<int, List<IStormworksLike>> AssetGroups = new Dictionary<int, List<IStormworksLike>>();
		/// <summary>
		/// Creates a new tile
		/// </summary>
		/// <param name="serializationIdentifier"></param>
		internal StormworksTileBase(string serializationIdentifier)
		{
			SerializationIdentifier = serializationIdentifier;
		}
		/// <summary>
		/// The number of assets attached to this tile.
		/// </summary>
		public int AssetInstanceCounter;
		/// <summary>
		/// Parents the IStormworksLike object to this tile. Sets the appropriate SerializationIdentifier and LoadableContainer on the object.
		/// This should be used instead of Node3D.AddChild() when parenting IStormworksLike Nodes.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="obj"></param>
		public void AddStormworksObject(IStormworksLike obj)
		{
			SetSerializationData(obj);
			AddChild((Node)obj);
		}
		private void AssignDefaultValues(XElement xml, IStormworksLike obj) //TODO: make this work for ID and parentID too
		{
			obj.Id = xml.Attribute("id")?.Value;
			obj.ParentId = xml.Attribute("parent_id")?.Value;
			obj.SeasonalFlag = SeasonalTypeParser.FromXMLValueString(xml.Attribute("seasonal_flags")?.Value);
			obj.AssetId = int.Parse(xml.Attribute("m_asset_id")?.Value ?? "0");
			if (obj.AssetId != 0)
			{
				AddToAssetGroup(obj);
			}
		}
		public T InstansiateObjectFromXML<T>(XElement xml) where T :
			Node3D,
			IStormworksLike,
			IStormworksLoadable<T>
		{
			var obj = T.LoadFromXML(xml);
			AssignDefaultValues(xml, obj); //this isnt pretty but will do
			obj.AddToGroup(obj.SeasonalFlag.ToString());
			if (obj.SeasonalFlag != SeasonalFlagType.None) { obj.Visible = false; }
			;
			AssetInstanceCounter = Mathf.Max(AssetInstanceCounter, obj.AssetId);
			AddStormworksObject(obj);
			return obj;
		}
		private void LoadObjectGroup<T>() where T :
			Node3D,
			IStormworksLike,
			IStormworksLoadable<T>
		{

		}
		private void AddToAssetGroup(IStormworksLike obj)
		{
			if (!AssetGroups.ContainsKey(obj.AssetId))
				AssetGroups[obj.AssetId] = new List<IStormworksLike>();
			AssetGroups[obj.AssetId].Add(obj);
		}
		public void SetSerializationData(IStormworksLike obj)
		{
			obj.AddToGroup(SerializationIdentifier);
			obj.AddToGroup(obj.ElementGroup);
			obj.SetNotifyLocalTransform(true);
			obj.TileContainer = this;
		}
		/// <summary>
		/// Loads the tile from an XDocument.
		/// </summary>
		/// <exception cref=""></exception>
		/// <param name="tileXML"></param>
		internal void LoadFromXML(XDocument tileXML)
		{
			var allMeshElements = tileXML.Descendants("meshes").Elements("mesh");
			var allPhysicsElements = tileXML.Descendants("physics_meshes").Elements("physics_mesh").ToList();
			foreach (XElement meshElement in allMeshElements)
			{
				var mesh = InstansiateObjectFromXML<StormworksMesh>(meshElement);
				foreach (XElement physicsElement in allPhysicsElements)
				{
					string PhysID = Path.GetFileNameWithoutExtension(physicsElement.Attribute("file_name").Value);
					string MeshPath = Path.GetFileNameWithoutExtension(mesh.RomPath);
					if (!(PhysID == MeshPath || PhysID == MeshPath + "_phys" || CheckSyncedTransforms(meshElement, physicsElement))) continue;
					var phys = StormworksPhys.LoadFromXML(physicsElement);
					AssignDefaultValues(physicsElement, phys);
					mesh.AddStormworksObject(phys);
					//clear it's transform since its parented
					phys.Transform = Transform3D.Identity;
					allPhysicsElements.Remove(physicsElement);
					//can only find one match
					break;
				}

				if (this is MalletAsset) mesh.IsTerrain = false; //HACK: this is silly  (sue me) but easiest way
			}
			foreach (XElement element in allPhysicsElements)
			{
				InstansiateObjectFromXML<StormworksPhys>(element);
			}
			void LoadGroup<T>(string groupName) where T :
				Node3D,
				IStormworksLike,
				IStormworksLoadable<T>
			{
				var elementsForGroup = tileXML.Descendants(groupName).Elements();
				foreach (XElement element in elementsForGroup)
				{
					InstansiateObjectFromXML<T>(element);
				}
			}
			//Generic Elements that do not require special handling
			LoadGroup<StormworksSpotLight>("lights_spot");
			LoadGroup<StormworksOmniLight>("lights_omni");
			LoadGroup<StormworksTubeLight>("lights_tube");
			LoadGroup<StormworksEditArea>("edit_areas");
			LoadGroup<StormworksInteractable>("interactables");
			LoadGroup<StormworksFire>("fires");
			LoadGroup<StormworksLadder>("ladders");
			LoadGroup<StormworksTrain>("train_tracks");
			LoadGroup<StormworksMineral>("mineral_rocks");
			LoadGroup<StormworksDynamicMarker>("dynamic_markers");
			LoadGroup<StormworksPerch>("perches");
			LoadGroup<StormworksRotationLogic>("rotation_logic_nodes");
			LoadGroup<StormworksLightLogic>("light_logic_nodes");
			LoadGroup<StormworksDoorLogic>("door_logic_nodes");
			LoadGroup<StormworksHangarDoorLogic>("hangar_door_logic_nodes");
			LoadGroup<StormworksAudioLogic>("audio_logic_nodes");
			LoadGroup<StormworksTileMarker>("tile_markers");
			LoadGroup<StormworksMissionZone>("mission_zones");
			LoadGroup<StormworksVolcanoMarker>("volcano_markers");
		}
		public void ReconstructAssets(XDocument tileXml)
		{
			var assetNames = tileXml.Root?.Element("mallet_asset_names")?.Elements("asset").ToDictionary(x => (int)x.Attribute("id"), x => (string)x.Attribute("name")) ?? new Dictionary<int, string>();
			foreach (var (assetId, group) in AssetGroups)
			{
				var asset = MalletAsset.FromExistingObjects(group, string.Empty, this, assetId);

				if (assetNames.TryGetValue(assetId, out var name))
					asset.AssetName = name;

				asset.BuildCollider();
			}	
		}
		public void SerializeObjectTransform(XElement objectRoot, IStormworksLike stormworksObject)
		{

			Transform3D localizedTransform = stormworksObject.GlobalTransform.LocalizeTransformPositionTo(GlobalTransform);
			if (localizedTransform == Transform3D.Identity) return;
			XElement transformElement = StormworksTransformConverter.ToTransformElement(localizedTransform);
			objectRoot.Add(transformElement);
		}
		public virtual XDocument SerializeToXML()
		{
			List<string> assets = new List<string>();
			XDocument tileXml = CreateEmptyTileDefinition();
			XElement definition = tileXml.Element("definition");
			XElement assetNames = definition.Element("mallet_asset_names");
			foreach (IStormworksLike stormworksObject in GetTree().GetNodesInGroup(SerializationIdentifier))
			{
				stormworksObject.TileContainer = this;
				XElement stormworksObjectXML = stormworksObject.SerializeToXML();
				if (stormworksObject.DefaultTransformSerialization)
				{
					SerializeObjectTransform(stormworksObjectXML, stormworksObject);
				}
				//Serialize default attributes
				stormworksObjectXML.Add(
					stormworksObject.Id != null ? new XAttribute("id", stormworksObject.Id) : null,
					stormworksObject.ParentId != null ? new XAttribute("parent_id", stormworksObject.ParentId) : null,
					stormworksObject.SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)stormworksObject.SeasonalFlag) : null,
					stormworksObject.AssetId != 0 ? new XAttribute("m_asset_id", stormworksObject.AssetId) : null
				);
				XElement rootForObject = definition.Element(stormworksObject.ElementGroup);
				if (rootForObject is null)
				{
					throw new TileSerializationException($"ElementType \"{stormworksObject.ElementGroup}\" is not valid!");
				}
				rootForObject.Add(stormworksObjectXML);
				if (stormworksObject.AssetId != 0) //HACK: This feels patchworky
				{ 
					Node currentNode = (Node)stormworksObject;
				
					while (currentNode != null && currentNode is not MalletAsset)
					{
						currentNode = currentNode.GetParent();
					}
				
					if (currentNode is MalletAsset asset)
					{
						if (!assetNames.Elements("asset")
							    .Any(x => (int)x.Attribute("id") == stormworksObject.AssetId))
						{
							assetNames.Add(new XElement("asset",
								new XAttribute("id", stormworksObject.AssetId),
								new XAttribute("name", asset.AssetName)
							));
						}
					}
				}
			}

			return tileXml;
		}
		public static XDocument CreateEmptyTileDefinition()
		{
			return new(
				new XDeclaration("1.0", "utf-	8", "yes"),
				new XElement("definition",
					new XElement("meshes"),

					new XElement("physics_objects"),
					new XElement("physics_meshes"),
					new XElement("physics_dynamics"),

					new XElement("lights_omni"),
					new XElement("lights_spot"),
					new XElement("lights_tube"),

					new XElement("screens"),
					new XElement("edit_areas"),
					new XElement("interactables"),

					new XElement("door_logic_nodes"),
					new XElement("light_logic_nodes"),
					new XElement("rotation_logic_nodes"),
					new XElement("hangar_door_logic_nodes"),
					new XElement("audio_logic_nodes"),

					new XElement("tile_markers"),
					new XElement("mission_zones"),
					new XElement("dynamic_markers"),

					new XElement("ladders"),
					new XElement("perches"),
					new XElement("fires"),

					new XElement("train_tracks"),
					new XElement("volcano_markers"),
					new XElement("mineral_rocks"), 
					new XElement("mallet_asset_names")
				)
			);
		}
		private static bool CheckSyncedTransforms(XElement MeshInstance, XElement PhysInstance)
		{
			Transform3D MeshTransform = StormworksTransformConverter.FromTransformElement(MeshInstance.Element("transform"));
			Transform3D PhysTransform = StormworksTransformConverter.FromTransformElement(PhysInstance.Element("transform"));
			if (MeshTransform == PhysTransform)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
	}
}