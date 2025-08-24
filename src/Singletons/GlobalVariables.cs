using System;
using System.Collections.Generic;
using Godot;
using Mallet.src.Enum;

namespace Mallet.src.Singletons
{
    public static class GlobalVariables
    {
        public static float CameraXSens { get; set; } = 1;
        public static float CameraYSens { get; set; } = 1;
        public static List<String> tilesCache { get; set; } = new List<String>();
        public static Dictionary<Node, bool> selectedMeshes { get; set; } = new Dictionary<Node, bool>();
        public static float zoom { get; set; }
        public static bool EditTerrain { get; set; } = false;
        public static bool GlobalDragging { get; set; } = false;
        public static string ActiveProjectName { get; set; } = "";
        public static string SteamAppFilepath { get; set; }
        public static string UserAppdataFilepath { get; set; }
        public static string SingleTileSelected { get; set; }
        public static ToolType ActiveTool { get; set; } = ToolType.Transform;
    }
}