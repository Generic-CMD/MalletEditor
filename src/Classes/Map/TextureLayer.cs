using System.Collections.Generic;
using Mallet.src.Enum;

namespace Mallet.src.Classes.Map
{
	public readonly struct TextureLayer(TextureLayerType textureLayerType, List<Vector3UV> combinedVectorData)
	{
		public readonly TextureLayerType TextureLayerType { get; } = textureLayerType;
		public readonly List<Vector3UV> combinedVector { get; } = combinedVectorData;
	}
}
