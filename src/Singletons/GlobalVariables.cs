using System;
using System.Collections.Generic;
using Godot;
using Mallet.src.Enum;

namespace Mallet.src.Singletons
{
    //TODO: Separate singletons into multiple
    //Editor preferences should probably be their own singleton
    public static class ProjectState
    {
        public static List<String> TilesSelectedLastSession { get; set; } = new();

    }
    public static class EditorState
    {
        public static List<String> LoadedTiles { get; set; } = new();
        public static string ActiveProjectName { get; set; } = "";
        public static ToolType ActiveTool { get; set; } = ToolType.Transform;
        public static float Zoom { get; set; }

        public static string TargetContinent;
    }

    public static class EditorPreferences
    {
        public static string StormworksSteamDirectory { get; set; }
        public static string StormworksAppDataDirectory { get; set; }
        public static float CameraXSens { get; set; } = 1;
        public static float CameraYSens { get; set; } = 1;
    }

}