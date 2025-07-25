using System;
using Mallet.src.Enum;

namespace Mallet.src.Classes.Mesh
{
    public struct StormworksSubMesh
    {
        public StormworksSubMesh(string name, UInt16 nameLengthBytes, ShaderType shader, UInt32 indexBufferStart, UInt32 indexBufferLength)
        {
            Name = name;
            NameLengthBytes = nameLengthBytes;
            Shader = shader;
            IndexBufferStart = indexBufferStart;
            IndexBufferLength = indexBufferLength;
        }
        public string Name { get; }
        public UInt16 NameLengthBytes { get; }
        public ShaderType Shader { get; }
        public UInt32 IndexBufferStart { get; }
        public UInt32 IndexBufferLength { get; }
    }
}
