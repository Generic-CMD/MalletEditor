using System;
using System.Collections.Generic;
using Godot;

namespace Mallet.src.Classes.Editor
{
	// Adapted from GDscript
	//https://minoqi.vercel.app/posts/godot-4-tutorials/poisson-disc-sampling-algorithm-godot-4-tutorial/


	public static class UniformPoissonDiskSampler
	{

		public static float MinDistance = 30.0f; // Minimum distance between points
		public static int SampleAttempts = 30;   // Number of attempts to place a point around an active point, avoids infinite loops
		public static float MaxDistanceMultiplier = 2.0f; // Multiplied to the minimum distance to get the max distance it'll look for a location from the point
		public static Vector2 ChunkSize;

		public static Vector2 PointOffset; // Adds an offset to the final position if needed

		public static Dictionary<(int, int), Vector2> Grid = new Dictionary<(int, int), Vector2>();
		public static float GridCellSize;
		public static List<Vector2> ActiveList = new List<Vector2>(); // Used for when generating the list of points
		public static List<Vector2> Points = new List<Vector2>(); // Stores the final points
		public static List<Vector2> UsedPoints = new List<Vector2>();

		private static readonly Random Rng = new Random();

		public static List<Vector2> PoissonDiscSamplingAlgorithm(Vector2 offset, Vector2 size, float min = 30.0f, int attempts = 30, float max = 2.0f)
		{
			ClearOld();
			ChunkSize = size;
			PointOffset = offset;
			MinDistance = Mathf.Max(min, 0.05f);
			SampleAttempts = attempts;
			MaxDistanceMultiplier = max;

			InitializeGrid();
			GeneratePoints();
			return Points;
		}

		public static void InitializeGrid()
		{
			GridCellSize = (float)(MinDistance / Math.Sqrt(2));
			Grid = new Dictionary<(int, int), Vector2>();
		}
		public static void GeneratePoints()
		{
			var firstPoint = new Vector2(Rng.NextSingle() * ChunkSize.X, Rng.NextSingle() * ChunkSize.Y);
			AddPoint(firstPoint);

			while (ActiveList.Count > 0)
			{
				var randInt = Rng.Next(ActiveList.Count);
				var point = ActiveList[randInt];

				var isFound = false;
				for (int i = 0; i <= SampleAttempts; i++)
				{
					var newPoint = GenerateRandomPointAround(point);
					if (IsValidPoint(newPoint))
					{
						AddPoint(newPoint);
						isFound = true;
						break;
					}
				}

				if (!isFound)
				{
					ActiveList[randInt] = ActiveList[ActiveList.Count - 1];
					ActiveList.RemoveAt(ActiveList.Count - 1);
				}
			}
		}

		public static void AddPoint(Vector2 point)
		{
			Points.Add(point);
			ActiveList.Add(point);
			var gridPos = PointToGridPos(point);
			Grid[((int)gridPos.X, (int)gridPos.Y)] = point;
		}

		public static Vector2 PointToGridPos(Vector2 point)
		{
			return new Vector2((int)(point.X / GridCellSize), (int)(point.Y / GridCellSize));
		}

		public static Vector2 GenerateRandomPointAround(Vector2 point)
		{
			var r = MinDistance + Rng.NextSingle() * (MaxDistanceMultiplier * MinDistance - MinDistance);
			var angle = Rng.NextSingle() * float.Tau;
			return point + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * r;
		}

		public static bool IsValidPoint(Vector2 point)
		{
			if (point.X < 0 || point.X >= ChunkSize.X || point.Y < 0 || point.Y >= ChunkSize.Y) return false;
			var gridPos = PointToGridPos(point);
			int gx = (int)gridPos.X;
			int gy = (int)gridPos.Y;
			for (int i = -1; i <= 2; i++)
			{
				for (int j = -1; j <= 2; j++)
				{
					if (Grid.TryGetValue((gx + i, gy + j), out var neighborPoint))
					{
						if (point.DistanceTo(neighborPoint) < MinDistance)
						{
							return false;
						}
					}
				}
			}
			return true;
		}
		private static void ClearOld()
		{
			Points.Clear();
			ActiveList.Clear();
			UsedPoints.Clear();
			Grid.Clear();
		}
	}
}