using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Extensions
{
	public static class TransformExtensions
	{
		public static Transform3D LocalizeTransformPositionTo(this Transform3D transform, Transform3D transformReference)
		{
			return new Transform3D(transform.Basis, transformReference.Origin * transform);
		}
	}
}
