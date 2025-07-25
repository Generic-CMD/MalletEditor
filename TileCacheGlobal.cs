using Godot;
using System;
using System.Collections.Generic;

public partial class TileCacheGlobal : Node
{
    public List<String> tilesCache;
    public Dictionary<Node, bool> selectedMeshes;
    public float zoom;
    public bool GlobalDragging;
    public override void _Ready()
    {
        // for future, check if active save file (if world new, global singleton for later) and if not then get list from save.json
        tilesCache = new List<String>();
        selectedMeshes = new Dictionary<Node, bool>();
        GlobalDragging = false;
    }
}
