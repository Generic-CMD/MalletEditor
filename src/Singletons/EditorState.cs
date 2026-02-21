using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Enum;

namespace Mallet.src.Singletons
{
    public class EditorState
    {
        public static List<String> LoadedTiles { get; set; } = new();
        public static string ActiveProjectName { get; set; } = "";
        public static ToolType ActiveTool { get; set; } = ToolType.Transform;
        public static float Zoom { get; set; }
        public static string TargetContinent;
		public static List<Node3D> SelectedObjects;
		public static int AssetInstanceCounter { get; set; }

    }
}
