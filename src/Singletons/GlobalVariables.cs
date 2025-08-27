using System;
using System.Collections.Generic;
using Godot;
using Mallet.src.Enum;

namespace Mallet.src.Singletons
{
    //TODO: Separate singletons into multiple
    //Editor preferences should probably be their own singleton
    public static class GlobalVariables
    {
        public static float CameraXSens { get; set; } = 1;
        public static float CameraYSens { get; set; } = 1;
        public static List<String> tilesCache { get; set; } = new List<String>();
        public static float Zoom { get; set; }
        public static string ActiveProjectName { get; set; } = "";
        public static string SteamAppFilepath { get; set; }
        public static string UserAppdataFilepath { get; set; }
        public static ToolType ActiveTool { get; set; } = ToolType.Transform;
    }
}