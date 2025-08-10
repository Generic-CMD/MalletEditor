using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Godot;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Converters;
public partial class RandomTileSelector : Node3D
{
    private List<string> a;
    private TileCacheGlobal GlobalVariables;
    private string TileDirectory;
    public void SelectRandomTile()
    {
        GlobalVariables = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");

        TileDirectory = $"{GlobalVariables.SteamAppFilepath}/rom/data/tiles";
        string[] AllFiles = Directory.GetFiles(TileDirectory, "*.xml");
        Random RandomClass = new Random();
    SKIPMOON:
        var RandomSelection = AllFiles[RandomClass.Next(AllFiles.Length)];
        if (RandomSelection.Contains("moon"))
        {
            goto SKIPMOON;
        }


        StormworksTile stormworksTile = new StormworksTile();
        stormworksTile.FileName = RandomSelection.GetFile().Split('.')[0];
        AddChild(stormworksTile);
        stormworksTile.LoadTile();

    }
}

