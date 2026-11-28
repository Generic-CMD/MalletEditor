using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	[GlobalClass]
	public partial class DeriveFailed : AcceptDialog //TODO: CREATE A CLASS FOR ALL OF THESE AND MAKE DIALOG TEXT A VARIABLE..
	{
		public DeriveFailed()
		{
			DialogText = "Could not find a tile to place the asset in. Make sure you're pointer is placed on a tile!";
			Size = new Vector2I(520, 100);
			InitialPosition = WindowInitialPosition.CenterMainWindowScreen;
			Visible = true;
		}
	}

	public partial class StormworksScene : Node3D
	{
		[Export] private MalletEditorServiceProvider EditorServiceProvider;
		[Export] public Node3D CameraTarget;
		private bool InitializedTiles = false;
		public override void _Ready()
		{
			//HACK: this could be done differently
			SettingsSaveHandler.OnSettingsSaved += () =>
			{
				ReloadTiles();
			};
			try
			{
				LoadTiles();
			}
			catch (Exception ex)
			{
				ExceptionDialog.Instance("Failed to load tiles!", ex);
			}
			AssetEditorState.RequestToAddAsset += AddNewAssetToTargetTile;
			EditorState.TileSelectionChanged += ToggleTileColliders;
			AssetEditorState.AssetSaved += ReplaceAssetInstances;
		}
		private void ToggleTileColliders(bool state)
		{
			foreach (StormworksTile tile in GetChildren().OfType<StormworksTile>())
			{
				if (tile.GetCollider() == null) return;
				tile.GetCollider().Disabled = !state;
			}
		} 
		public override void _ExitTree()
		{
			AssetEditorState.RequestToAddAsset -= AddNewAssetToTargetTile;
			EditorState.TileSelectionChanged -= ToggleTileColliders;
			AssetEditorState.AssetSaved -= ReplaceAssetInstances;
		}
		private void AddNewAssetToTargetTile(AssetObjectController controller)
		{
			var parentTile = EditorServiceProvider.GetActiveTile();
			if (parentTile == null)
			{
				NotificationDialog.Instance("Could not find a tile to place the asset in. Make sure you're pointer is placed on a tile!");
				return;
			}
			parentTile.AssetInstanceCounter++;
			var newAsset = SpawnAsset(parentTile, controller.AssetSaveFilePath, parentTile.AssetInstanceCounter);
			newAsset.GlobalPosition = CameraTarget.GlobalPosition;
		}
		private MalletAsset SpawnAsset(StormworksTileBase tile, string filePath, int assetId)
		{
			var newAsset = MalletAsset.InitializeAsset(filePath, tile, assetId: assetId);
			tile.AddChild(newAsset);
			newAsset.GroupChildren(tile, assetId);
			var suffix = $"_a{assetId}";
			//TODO: Investigate more performant way?
			foreach (IStormworksLike child in newAsset.GetChildren().OfType<IStormworksLike>())
			{
				if (child.Id is not null)
				{
					child.Id = $"{child.Id}{suffix}";
				}

				if (child.ParentId is not null)
				{
					child.ParentId = $"{child.ParentId}{suffix}";
				}
				if (child is StormworksInteractable interactable)
				{
					interactable.TargetObjectId = $"{interactable.TargetObjectId}{suffix}";
				}
				if (child is StormworksDoorLogic doorlogic)
				{
					doorlogic.TargetA = $"{doorlogic.TargetA}{suffix}";
					doorlogic.TargetB = $"{doorlogic.TargetB}{suffix}";
					doorlogic.TargetMovable = $"{doorlogic.TargetMovable}{suffix}";
				}
				if (child is StormworksHangarDoorLogic hangerdoorlogic) 
				{
					foreach (string id in hangerdoorlogic.TargetIds)
					{
						var index = Array.IndexOf(hangerdoorlogic.TargetIds, id);
						hangerdoorlogic.TargetIds[index] = $"{id}{suffix}";
					}
				}
				if (child is StormworksLightLogic lightlogic)
				{
					lightlogic.Target = $"{lightlogic.Target}{suffix}";
				}

				if (child is StormworksRotationLogic rotationlogic)
				{
					rotationlogic.Target = $"{rotationlogic.Target}{suffix}";
				}
			}
			return newAsset;
		}
		private void ReplaceAssetInstances(string assetName, string filePath)
		{
			if (!File.Exists(filePath)) return;
			var camera = GetViewport().GetCamera3D() as EditorCamera;
			foreach (StormworksTile tile in GetChildren().OfType<StormworksTile>())
			{
				foreach (MalletAsset oldAsset in tile.GetChildren().OfType<MalletAsset>().Where(x => x.AssetName == assetName).ToList())
				{
					var assetId = oldAsset.AssetId;
					var globalTransform = oldAsset.GlobalTransform;
					if (EditorState.SelectedObjects != null && EditorState.SelectedObjects.Contains(oldAsset))
					{
						camera?.DeselectObject(oldAsset);
					}

					try
					{
						var newAsset = SpawnAsset(tile, filePath, assetId);
						newAsset.GlobalTransform = globalTransform;
						tile.RemoveChild(oldAsset);
						oldAsset.QueueFree();
					}
					catch (Exception ex)
					{
						ExceptionDialog.Instance("Failed to spawn asset!", ex);
					}
	
				}
			}
		}
		
		private void LoadTile(string filename)
		{
			string path = ProjectResourceResolver.ResolveGlobalPath(@$"data/tiles/{filename}.xml");
			GD.Print($"resolved path for tile: {path}");
			var newTile = StormworksTile.LoadFromXML(path);
			AddChild(newTile);
			newTile.BuildColliders();
			newTile.PositionByFilename();
			newTile.InstanceOcean();
			newTile.ReconstructAssets(IntermediateTileXMLConverter.FromStormworksRepresentation(path));
		}
		public void ReloadTiles()
		{
			if (!InitializedTiles)
			{
				throw new InvalidOperationException("Tiles are not loaded.");
			}
			InitializedTiles = false;
			List<StormworksTile> oldTiles = [];
			foreach (StormworksTile child in GetChildren().OfType<StormworksTile>())
			{
				oldTiles.Add(child);
				RemoveChild(child);
			}
			try
			{
				LoadTiles();
			}
			catch
			{
				//HACK: StormworksScene can be partially loaded
				foreach (StormworksTile child in GetChildren().OfType<StormworksTile>())
				{
					RemoveChild(child);
				}
				//Restore old tiles
				foreach (StormworksTile oldTile in oldTiles)
				{
					AddChild(oldTile);
				}
				throw;
			}
			finally
			{
				InitializedTiles = true;
			}
		}
		public void LoadTiles()
		{
			if (InitializedTiles)
			{
				//Todo: figure out a better error for this
				throw new NotImplementedException("Tiles already initialized.");
			}
			//check for duplicate references to same tile in the tile list (should never happen, but who knows)
			EditorState.LoadedTiles = EditorState.LoadedTiles.Distinct().ToList();

			// Load Tiles
			foreach (string tileFilename in EditorState.LoadedTiles)
			{
				LoadTile(tileFilename);
			}
			// Position them so they are center to the camera
			PositionContents();
			InitializedTiles = true;
		}
		private void PositionContents()
		{
			float minX = float.MaxValue, maxX = float.MinValue;
			float minZ = float.MaxValue, maxZ = float.MinValue;
			foreach (Node3D tile in GetChildren())
			{
				minX = Mathf.Min(tile.Position.X, minX);
				maxX = Mathf.Max(tile.Position.X, maxX);
				minZ = Mathf.Min(tile.Position.Z, minZ);
				maxZ = Mathf.Max(tile.Position.Z, maxZ);
			}
			Position = new Vector3(-(minX + maxX) / 2, 0, (minZ + maxZ) / 2);
		}
		public void Save()
		{
			string initialPath = Path.Join
			(
				EditorPreferences.StormworksAppDataDirectory,
				"data/mods",
				EditorState.ActiveProjectName,
				"/data/tiles"
			);
			foreach (Node potentialTile in GetChildren())
			{
				if (potentialTile is StormworksTile tile)
				{
					XDocument serializedTile = tile.SerializeToXML();

					string intermediateTile = IntermediateTileXMLConverter.ToStormworksRepresentation(serializedTile);
					File.WriteAllText(Path.Join(initialPath, tile.Name + ".xml"), intermediateTile);
					if (tile.HasTrees())
					{
						XDocument tileTrees = tile.Trees.SerializeToXML();
						//string intermediateTrees = IntermediateTileXMLConverter.ToStormworksRepresentation(tileTrees);
						File.WriteAllText(Path.Join(initialPath, tile.Name + "_instances.xml"), tileTrees.ToString());
					}
				}
			}
		}
	}
}