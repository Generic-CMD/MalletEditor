
using System;
using System.IO;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.Tile;
using Mallet.src.Enum;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.Editor
{
	//Utility class for providing services that exist across the asset editor and the main editor.
	[GlobalClass]
	public partial class MalletEditorServiceProvider : Node
	{
		[Export] private Node3D Cursor;
		[Export] private StormworksScene EditorScene;
		public override void _Ready()
		{
			Cursor = Cursor ?? throw new MissingNodeReferenceException("Cursor");
			EditorScene = EditorScene ?? throw new MissingNodeReferenceException("EditorScene");
		}


		public StormworksTile GetTileFromPosition(Vector2 position)
		{
			foreach (StormworksTile Tile in EditorScene.GetChildren())
			{
				var Tile2DPosition = new Vector2(Tile.GlobalPosition.X, Tile.GlobalPosition.Z);
				var XDifference = Math.Abs(position.X - Tile2DPosition.X);
				var YDifference = Math.Abs(position.Y - Tile2DPosition.Y);

				if (XDifference <= 500 && YDifference <= 500)
				{
					return Tile;
				}
			}
			return null;
		}
		public StormworksTileBase GetActiveTile()
		{
			if (ProjectState.CurrentArtificalScene is AssetEditorRoot) //TODO: refactor whereever notify artscene changed to work with editors not roots, its not that important for now though
			{
				return (StormworksTileBase)ProjectState.CurrentArtificalScene.GetChild(0).GetChild(0); // doubled because the root to the asset scene--not mallet asset itself--is referenced as "art scene"
			}
			else
			{
				var pos2d = new Vector2(Cursor.GlobalPosition.X, Cursor.GlobalPosition.Z);
				GD.Print($" position of cursor resolved to (x:{pos2d.X} y: {pos2d.Y})");
				var tile = GetTileFromPosition(pos2d);
				GD.Print($" tile of cursor resolved to {tile.Name}");
				return tile;
			}

		}
		private void CreateAssociatedPhys(string rompath, string filepath, IStormworksLike obj, StormworksTileBase tile, string firstPath)
		{
			var newPath = Path.Combine(rompath.GetBaseDir(), filepath.GetFile()); 
			if (!File.Exists(newPath))
			{
				File.Copy(firstPath, newPath, false);
			}
			var physObj = StormworksPhys.LoadFromMesh(ProjectResourceResolver.GetRomPath(newPath));
			physObj.Transform = Transform3D.Identity;
			obj.AddChild(physObj);
			var mesh = obj as Mesh;
			tile.SetSerializationData(physObj);
		}
		public IStormworksLike SpawnObjectInActiveTile(AddType selectedObject, string romPath = "", string firstPath = "", StormworksTileBase tileoverride = null)
		{
			IStormworksLike obj;
			StormworksTileBase tile;
			if (tileoverride is not null)//HACK: bleh
			{
				tile = tileoverride;
			}
			else
			{
				tile = GetActiveTile();
			}
			switch (selectedObject)
			{
				case AddType.Mesh:
					obj = StormworksMesh.CreateFromMesh(ProjectResourceResolver.GetRomPath(romPath));
					var filename = Path.GetFileNameWithoutExtension(romPath);

					var phys1 = $"{filename}.phys"; var phys2 = $"{filename}_phys.phys";

					string baseDir;
					if (firstPath == string.Empty)
					{
						baseDir = romPath.GetBaseDir();
					}
					else
					{
						baseDir = firstPath.GetBaseDir();
					}
					var physPath1 = Path.Combine(baseDir, phys1);
					var physPath2 = Path.Combine(baseDir, phys2);
					GD.Print(physPath1, physPath2);
					if (File.Exists(physPath1))
					{
						var oldPath = Path.Combine(baseDir, physPath1);	
						CreateAssociatedPhys(romPath, physPath1, obj, tile, oldPath);
					}
					else if (File.Exists(physPath2))
					{
						var oldPath = Path.Combine(baseDir, physPath2);
						CreateAssociatedPhys(romPath, physPath2, obj, tile, oldPath);
					}
					break;
				case AddType.PhysicsMesh: obj = StormworksPhys.LoadFromMesh(ProjectResourceResolver.GetRomPath(romPath)); break;
				case AddType.OmniLight: obj = StormworksOmniLight.CreateDefault(1f); break;
				case AddType.SpotLight: obj = StormworksSpotLight.CreateDefault(); break;
				case AddType.TubeLight: obj = StormworksTubeLight.CreateDefault(); break;
				case AddType.Screen: obj = StormworksScreen.CreateDefault(); break;
				case AddType.EditArea: obj = StormworksEditArea.CreateDefault(); break;
				case AddType.Interactable: obj = StormworksInteractable.CreateDefault(); break;
				case AddType.RotationLogicNode: obj = StormworksRotationLogic.CreateDefault(); break;
				case AddType.LightLogicNode: obj = StormworksLightLogic.CreateDefault(); break;
				case AddType.DoorLogicNode: obj = StormworksDoorLogic.CreateDefault(); break;
				case AddType.HangarDoorLogicNode: obj = StormworksHangarDoorLogic.CreateDefault(); break;
				case AddType.AudioLogicNode: obj = StormworksAudioLogic.CreateDefault(); break;
				case AddType.TileMarker: obj = StormworksTileMarker.CreateDefault(); break;
				case AddType.MissionZone: obj = StormworksMissionZone.CreateDefault(); break;
				case AddType.DynamicMarker: obj = StormworksDynamicMarker.CreateDefault(); break;
				case AddType.Ladder: obj = StormworksLadder.CreateDefault(); break;
				case AddType.Perch: obj = StormworksPerch.CreateDefault(); break;
				case AddType.Fire: obj = StormworksFire.CreateDefault(); break;
				case AddType.TrainTracks: obj = StormworksTrain.CreateDefault(); break;
				case AddType.Mineral: obj = StormworksMineral.CreateDefault(); break;
				case AddType.VolcanoMarker: obj = StormworksVolcanoMarker.CreateDefault(); break;
				default: obj = null; break;
			}
			tile.AddStormworksObject(obj);
			obj.BuildCollider(); //HACK: this may be double building colliders for some objects
			obj.GlobalPosition = Cursor.GlobalPosition;
			return obj;
		}

	}
}
