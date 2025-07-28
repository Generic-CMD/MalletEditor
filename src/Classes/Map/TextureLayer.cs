using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Map
{
    public readonly struct TextureLayer(TextureLayerType textureLayerType, List<Vector3UV> combinedVectorData)
    {
        public readonly TextureLayerType TextureLayerType { get; } = textureLayerType;
        public readonly List<Vector3UV> combinedVector { get; } = combinedVectorData;
    }
}
