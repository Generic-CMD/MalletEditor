using Godot;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using System.IO;
using System;
using System.Xml.Linq;
using Mallet.src.Static;
using Mallet.src.Classes.Editor;
using System.Linq;
using Mallet.src.AssetEditor;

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
		[Export]
		public Node3D CameraTarget;

		private bool InitializedTiles = false;
		public override void _Ready()
		{
			LoadTiles();
			AssetEditorState.RequestToAddAsset += AddNewAssetToTargetTile;
		}

		private void AddNewAssetToTargetTile(AssetObjectController controller)
		{
			Node3D ParentNode = null;
			var Camera2DPosition = new Vector2(CameraTarget.GlobalPosition.X, CameraTarget.GlobalPosition.Z);
			foreach (StormworksTile Tile in GetChildren()) //HACK: exact code exists in addobjectmenu.. potentially create a class?
			{
				var Tile2DPosition = new Vector2(Tile.GlobalPosition.X, Tile.GlobalPosition.Z);
				var XDifference = Math.Abs(Camera2DPosition.X - Tile2DPosition.X);
				var YDifference = Math.Abs(Camera2DPosition.Y - Tile2DPosition.Y);

				if (XDifference <= 500 && YDifference <= 500)
				{
					ParentNode = Tile;
					break;
				}
			}

			if (ParentNode == null)
			{
				var warning = new DeriveFailed();
				AddChild(warning);
				return;
			}

			var assetObject = new MalletAsset(controller.AssetSaveFilePath, controller.Name)
			{
				IsPacked = true
			};
			assetObject.BuildCollider();
			ParentNode.AddChild(assetObject);
			assetObject.GlobalPosition = CameraTarget.GlobalPosition;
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
                //Todo: error handling
                StormworksTile NewTile = new(tileFilename,false);
                GD.Print(tileFilename);
                string path = ProjectResourceResolver.FilePathExistsInMod($"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles/{tileFilename}.xml");
                AddChild(NewTile);
				NewTile.LoadFromXML(path);
				NewTile.LoadTrees();
				NewTile.BuildColliders();
				NewTile.PositionByFilename();
				NewTile.InstanceOcean();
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
                    File.WriteAllText(Path.Join(initialPath, tile.Name+".xml"), intermediateTile);
                    if (tile.HasTrees())
                    {
                        XDocument tileTrees = tile.Trees.SerializeToXML();
                        string intermediateTrees = IntermediateTileXMLConverter.ToStormworksRepresentation(tileTrees);
                        File.WriteAllText(Path.Join(initialPath, tile.Name + "_instances.xml"), intermediateTrees);
                    }
                }
			}
		}
	}
}
