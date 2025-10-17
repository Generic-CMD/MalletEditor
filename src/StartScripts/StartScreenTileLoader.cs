using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Godot;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Converters;
using Mallet.src.Singletons;
public partial class StartScreenTileLoader : Node3D
{
    private string TileDirectory;
    public void SelectRandomTile()
    {
        TileDirectory = $"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles";
        string[] AllFiles = Directory.GetFiles(TileDirectory, "*.xml");
        Random RandomClass = new();
        //TODO: goto is kind of bad practice, should probably just use a loop and continue; to select randomly.
    SKIPMOON:
        var RandomSelection = AllFiles[RandomClass.Next(AllFiles.Length)];
        if (RandomSelection.Contains("moon") || RandomSelection.Contains("track") ||RandomSelection.Contains("island_33") || RandomSelection.Contains("mega_island") || RandomSelection.Contains("arid_island") || RandomSelection.Contains("arctic") || RandomSelection.Contains("volcanic"))
        {
            goto SKIPMOON;
        }
        StormworksTile stormworksTile = new(RandomSelection.GetBaseName(),true);
        GD.Print("RANDOM: " + RandomSelection);
        stormworksTile.LoadFromXML(RandomSelection);
        AddChild(stormworksTile);
    }
}

