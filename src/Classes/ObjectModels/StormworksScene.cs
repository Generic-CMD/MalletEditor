using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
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
		}
		private void ToggleTileColliders(bool state)
		{
			foreach (StormworksTile tile in GetChildren())
			{
				if (tile.GetCollider() == null) return;
				tile.GetCollider().Disabled = !state;
			}
		}
		private void AddNewAssetToTargetTile(AssetObjectController controller)
		{
			var parentTile = EditorServiceProvider.GetActiveTile();
			if (parentTile == null)
			{
				var warning = new DeriveFailed();
				AddChild(warning);
				return;
			}
			parentTile.AssetInstanceCounter++;
			var newAsset = MalletAsset.InitializeAsset(controller.AssetSaveFilePath, parentTile);
			parentTile.AddChild(newAsset);
			newAsset.GroupChildren(parentTile);
			newAsset.GlobalPosition = CameraTarget.GlobalPosition;
		}
		private void LoadTile(string filename)
		{
			string path = ProjectResourceResolver.ResolveGlobalPath(@$"data\tiles\{filename}.xml");
			GD.Print($"resolved path for tile: {path}");
			var newTile = StormworksTile.LoadFromXML(path);
			//newTile.BuildColliders();
			newTile.PositionByFilename();
			newTile.InstanceOcean();
			newTile.ReconstructAssets();
			CallDeferred(MethodName.AddChild,newTile);
		}
		public void ReloadTiles()
		{
			if (!InitializedTiles)
			{
				throw new InvalidOperationException("Tiles are not loaded.");
			}
			InitializedTiles = false;
			List<StormworksTile> oldTiles = [];
			foreach (StormworksTile child in GetChildren())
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
				foreach (StormworksTile child in GetChildren())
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
			Task.Run(() =>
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
			});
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