using System;
using System.Collections.Generic;
using Godot;

namespace Mallet.src.Singletons
{
    public static class ProjectState
    {
        public static List<String> TilesSelectedLastSession { get; set; } = new();

        public static Node3D CurrentArtificalScene;

        public static event Action<Node3D> ArtificalSceneChanged;

        public static void NotifyArtSceneChanged(Node3D node)
        {
            CurrentArtificalScene = node;
            ArtificalSceneChanged.Invoke(node);
        }
    }
}
