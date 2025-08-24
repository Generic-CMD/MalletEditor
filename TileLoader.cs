using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Godot;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Converters;
using Mallet.src.Singletons;
public partial class TileLoader : Node3D
{

    private float minX = float.MaxValue, maxX = float.MinValue;
    private float minZ = float.MaxValue, maxZ = float.MinValue;
    public override void _Ready()
    {

        List<string> SelectedTiles = GlobalVariables.tilesCache;

        foreach (string tile in SelectedTiles)
        {

            StormworksTile NewTile = new StormworksTile();
            NewTile.FileName = tile;

            AddChild(NewTile);
            NewTile.LoadTile();
            NewTile.PositionTileByFile();
            PositionTileParent();
        }
    }
    private void PositionTileParent()
    {
        var LoadedTiles = GetChildren();
        foreach (Node3D Tile in LoadedTiles)
        {
            if (Tile is not StormworksTile)
            {
                continue;
            }

            // create a "bounding box" of sorts around all tiles, but its more like discovering a common offset based on the edge tiles
            //min, max is used to determine which tiles are on the edges - generic stinks^tm
            minX = Mathf.Min(Tile.Position.X, minX);
            maxX = Mathf.Max(Tile.Position.X, maxX);
            minZ = Mathf.Min(Tile.Position.Z, minZ);
            maxZ = Mathf.Max(Tile.Position.Z, maxZ);
        }

        Position = new Vector3(-(minX + maxX) / 2, 0, (minZ + maxZ) / 2);
        MeshInstance3D OceanMesh = GetNode<MeshInstance3D>("/root/Root/Environment/Tiles/ocean");

        OceanMesh.Mesh = new PlaneMesh()
        {
            Size = new Vector2((maxX - minX) + 1000, (maxZ - minZ) + 1000)
        };
        OceanMesh.Position = new Vector3((minX + maxX) / 2, 0, (minZ + maxZ) / 2);
        //var OceanStatic = new StaticBody3D();
        //var OceanObj = new CollisionShape3D();
        //OceanObj.Shape = OceanMesh.Mesh.CreateTrimeshShape();
        //OceanStatic.AddChild(OceanObj);
        //OceanMesh.AddChild(OceanStatic);
    }
}


    