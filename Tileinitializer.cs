using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.Xml;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Mesh;
using Mallet.src.Converters;
using Mallet.src.Extensions;
public partial class Tileinitializer : Node3D
{
    private TileCacheGlobal tileCache;
    private PlaneMesh oceanPlaneMesh;
    private List<string> tilesSelected;
    private float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
    private MeshInstance3D OceanPlane;

    public override void _Ready()
    {
        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        tilesSelected = tileCache.tilesCache;

        OceanPlane = GetNode<MeshInstance3D>("ocean");

        foreach (string filename in tilesSelected)
        {
            //InternalStateInitializers.InitializeTileandMeshes(this, filename,tileCache.SteamAppFilepath);
            //InternalStateInitializers.InitializeTrees(this,filename,tileCache.SteamAppFilepath);
            //InternalStateInitializers.InitializeLights(this, filename, tileCache.SteamAppFilepath);
            
            var length = tilesSelected.Count();
            
        }
    }
}

