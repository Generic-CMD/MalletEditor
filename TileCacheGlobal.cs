using Godot;
using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.Text.Json;
//TODO: Change name
public partial class TileCacheGlobal : Node
{
    public List<String> tilesCache;
    public Dictionary<Node, bool> selectedMeshes;
    public float zoom;
    public bool EditTerrain;
    public bool GlobalDragging;
    public string ActiveProjectName;
    public string SteamAppFilepath;
    public string UserAppdataFilepath;
    public string SingleTileSelected;
    public ToolType ActiveTool;
    public override void _Ready()
    {
        // for future, check if active save file (if world new, global singleton for later) and if not then get list from save.json
        tilesCache = new List<String>();
        EditTerrain = false;
        selectedMeshes = new Dictionary<Node, bool>();
        GlobalDragging = false;
        ActiveProjectName = "";
        GD.Print("Global Vars have been READIED");
    }


}
