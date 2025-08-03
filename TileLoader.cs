using Godot;
using Mallet.src.Converters;
using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Mallet.src.Classes.ObjectModels;
public partial class TileLoader : Node3D
{
    TileCacheGlobal globalVars;
    float minX = float.MaxValue, maxX = float.MinValue;
    float minZ = float.MaxValue, maxZ = float.MinValue; 
    public override void _Ready()
    {
        globalVars = GetNode <TileCacheGlobal> ("/root/TileCacheGlobal");
        LoadSelectedTiles();
    }
    private void LoadSelectedTiles()
    {
        List<string> SelectedTiles = globalVars.tilesCache;
        foreach (string tile in SelectedTiles)
        {
            //(Obvious probably) getting a sane XDocument from filepath
            XDocument TileXML = IntermediateTileXMLConverter.fromStormworksRepresentation(ProjectSettings.GlobalizePath($@"{globalVars.SteamAppFilepath}/rom/data/tiles/{tile}.xml"));
           
            //create parent node
            StormworksTile TileParentNode = new();
            TileParentNode.Name = tile;
            AddChild(TileParentNode);
            TileParentNode.PositionTileByFile(tile);

            #region Load Tile Meshes
            var AllMeshElements = TileXML.Descendants("meshes").Elements("mesh");
            
            foreach (XElement MeshElement in AllMeshElements)
            {
                GD.Print("shi running twin" + MeshElement);
                StormworksMesh NewMesh = new();
                TileParentNode.AddChild(NewMesh);
                NewMesh.LoadFromXML(MeshElement);
                NewMesh.GenerateColliderFromMesh();
                
            }
            #endregion

            #region Load Lights in Tile
            //Omni Lights
            var AllOmniElements = TileXML.Descendants("lights_omni").Elements("light");

            foreach (XElement OmniElement in AllOmniElements)
            {
                StormworksOmniLight NewOmniLight = new();
                TileParentNode.AddChild(NewOmniLight);
                NewOmniLight.LoadFromXML(OmniElement);
 
            }
            //Spot Lights

            var AllSpotElements = TileXML.Descendants("lights_spot").Elements("light");

            foreach (XElement SpotElement in AllSpotElements)
            {
                StormworksSpotLight NewSpotLight = new();
                TileParentNode.AddChild(NewSpotLight);
                NewSpotLight.LoadFromXML(SpotElement);

            }
            #endregion
        }

        //OFFSET TILES PARENT TO CENTER WORKSPACE IN EDITORSPACE
        var LoadedTiles = GetChildren();
        foreach (Node3D Tile in LoadedTiles)
        {
            if (Tile is not StormworksTile)
            {
                continue;
            }

            // First create a "bounding box" of sorts around all tiles, but its more like discovering a common offset based on the edge tiles
            //min, max is used to determine which tiles are on the edges - generic stinks^tm
            minX = Mathf.Min(Tile.Position.X, minX);
            maxX = Mathf.Max(Tile.Position.X, maxX);
            minZ = Mathf.Min(Tile.Position.Z, minZ);
            maxZ = Mathf.Max(Tile.Position.Z, maxZ);
        }

        Position = new Vector3(-(minX + maxX)/2,0,-(minZ+maxZ)/2);
        MeshInstance3D OceanMesh = GetNode<MeshInstance3D>("ocean");

        OceanMesh.Mesh = new PlaneMesh()
        {
            Size = new Vector2((maxX - minX) + 1000, (maxZ - minZ) + 1000)
        };
        OceanMesh.Position = new Vector3((minX + maxX) / 2, 0, (minZ + maxZ) / 2);
    }
}


