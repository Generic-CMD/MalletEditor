using Godot;

namespace Mallet.src.Extensions
{
	public static class TransformExtensions
	{
		public static Transform3D LocalizeTransformPositionTo(this Transform3D transform, Transform3D transformReference)
		{
			return transformReference.AffineInverse() * transform;
		}
	}
}
