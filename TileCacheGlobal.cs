using Godot;
using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.Text.Json;
//TODO: Change name
public partial class TileCacheGlobal : Node
{
    public List<String> tilesCache { get; set; }
    public Dictionary<Node, bool> selectedMeshes { get; set; }
    public float zoom { get; set; }
    public bool EditTerrain { get; set; }
    public bool GlobalDragging { get; set; }
    public string ActiveProjectName { get; set; }
    public string SteamAppFilepath { get; set; }
    public string UserAppdataFilepath { get; set; }
    public string SingleTileSelected { get; set; }
    public ToolType ActiveTool{ get; set; }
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
