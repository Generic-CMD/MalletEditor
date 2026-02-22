
using System;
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
		//HACK: REFACTOR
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
				var pos2d = new Vector2(Cursor.Position.X,Cursor.Position.Z);
				return GetTileFromPosition(pos2d);
			}
			
		}

		public IStormworksLike SpawnObjectInActiveTile(AddType selectedObject, string romPath = null)
		{
			IStormworksLike obj;
			switch (selectedObject)
			{
				case AddType.Mesh: obj = StormworksMesh.CreateFromMesh(ProjectResourceResolver.GetRomPath(romPath)); break;
				case AddType.PhysicsMesh: obj = StormworksPhys.LoadFromMesh(ProjectResourceResolver.GetRomPath(romPath)); break;
				case AddType.OmniLight: obj = StormworksOmniLight.CreateDefault(); break;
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
			var tile = GetActiveTile();
			tile.AddStormworksObject(obj);
			obj.BuildCollider(); //HACK: this may be double building colliders for some objects
			obj.GlobalPosition = Cursor.GlobalPosition;
			return obj;
		}
		
	}
}
