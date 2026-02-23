using System;

namespace Mallet.src.Classes.Map
{
	public readonly struct MapBinTriangle(UInt16 point1, UInt16 point2, UInt16 point3)
	{
		public readonly UInt16 Point1 { get; } = point1;
		public readonly UInt16 Point2 { get; } = point2;
		public readonly UInt16 Point3 { get; } = point3;

	}
}
