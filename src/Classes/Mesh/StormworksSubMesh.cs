using System;
using Mallet.src.Enum;

namespace Mallet.src.Classes.Mesh
{
    public readonly struct StormworksSubMesh(string name, UInt16 nameLengthBytes, ShaderType shader, UInt32 indexBufferStart, UInt32 indexBufferLength)
    {
        public readonly string Name { get; } = name;
        public readonly UInt16 NameLengthBytes { get; } = nameLengthBytes;
        public readonly ShaderType Shader { get; } = shader;
        public readonly UInt32 IndexBufferStart { get; } = indexBufferStart;
        public readonly UInt32 IndexBufferLength { get; } = indexBufferLength;
    }
}
