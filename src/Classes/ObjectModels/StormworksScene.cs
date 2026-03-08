using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.Resources;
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
		private class TileTaskResult
		{
			public bool Status;
			public string Filename;
			public Exception Exception;
		}
		[Export] private MalletEditorServiceProvider EditorServiceProvider;
		[Export] public Node3D CameraTarget;

		private bool InitializedTiles = false;
		public override void _Ready()
		{
			try
			{
				LoadTiles();
			}
			catch (Exception ex)
			{
				ExceptionDialog.Instance("Failed to load tiles!", ex);
			}
			EditorState.TileSelectionChanged += ToggleTileColliders;
			AssetEditorState.RequestToAddAsset += AddNewAssetToTargetTile;
		}
		public override void _Process(double delta)
		{
			GodotResourceServer.ProcessMainThread();
		}
		private void ToggleTileColliders(bool state)
		{
			foreach (StormworksTile tile in GetChildren())
			{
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
		private async Task<TileTaskResult> LoadTile(string filename, IProgress<string> progress)
		{
			try
			{
				string path = ProjectResourceResolver.ResolveGlobalPath(@$"data\tiles\{filename}.xml");
				var newTile = await StormworksTile.LoadFromXMLAsync(path);
				progress.Report($"Loaded {filename}.xml");

				newTile.ReconstructAssets();
				CallDeferred(MethodName.SyncTile, newTile);
				return new TileTaskResult() { Status = true };
			}
			catch (Exception ex)
			{
				return new TileTaskResult { Status = false, Filename = filename, Exception = ex };
			}
		}
		private void SyncTile(StormworksTile tile)
		{
			AddChild(tile);
			tile.PositionByFilename();
			tile.InstanceOcean();
			//tile.BuildColliders();
			if (tile.Trees is not null)
				tile.AddChild(tile.Trees);
		}
		public async void LoadTiles()
		{
			if (InitializedTiles)
			{
				//Todo: figure out a better error for this
				throw new NotImplementedException("Tiles already initialized.");
			}
			//check for duplicate references to same tile in the tile list (should never happen, but who knows)
			EditorState.LoadedTiles = EditorState.LoadedTiles.Distinct().ToList();

			var loadingDialog = LoadingDialog.Instance(EditorState.LoadedTiles.Count);

			// Load Tiles
			List<Task<TileTaskResult>> tasks = [];
			foreach (string tileFilename in EditorState.LoadedTiles)
			{
				Task<TileTaskResult> loadTask = LoadTile(tileFilename,loadingDialog);
				tasks.Add(loadTask);
			}
			await Task.WhenAll(tasks);
			foreach (Task<TileTaskResult> task in tasks)
			{
				if (task.Result.Status) continue;
				ExceptionDialog.Instance($"Failed to load tile {task.Result.Filename}!", task.Result.Exception);
			} 
			loadingDialog.QueueFree();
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
