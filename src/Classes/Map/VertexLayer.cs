using Mallet.src.Enum;
using System.Collections.Generic;
using Godot;

namespace Mallet.src.Classes.Map
{
    public readonly struct VertexLayer(List<Vector2> Vertices, VertexLayerType vertexLayerType, List<MapBinTriangle> triangles)
    {
        public readonly List<Vector2> Vertices { get; } = Vertices;
        public readonly List<MapBinTriangle> Triangles { get; } = triangles;
        public readonly VertexLayerType VertexLayerType { get; } = vertexLayerType;
    }
}
