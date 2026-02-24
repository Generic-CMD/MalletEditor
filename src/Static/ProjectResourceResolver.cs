using System;
using System.Collections.Generic;
using System.IO;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Singletons;

namespace Mallet.src.Static
{
	public static class ProjectResourceResolver
	{
		/// <summary>
		/// Resolves the global path from a rom path that exists either in the stormworks directory or mod directory<br/>
		/// Note: <b>This will ALWAYS prefer the mod folder over the stormworks directory to avoid conflict.</b><br/>
		/// </summary>
		/// <remarks>
		/// The path should have no leading "/" and should be assumed to be pre-rooted in rom.<br/>
		/// An example argument would look like:<code>"meshes/thing.mesh"</code>
		/// </remarks>
		/// <returns>
		/// The global path of the rom-relative path, or <b>Null</b> if it doesn't exist.
		/// </returns>
		public static string ResolveGlobalPath(string rompath)
		{
			ArgumentNullException.ThrowIfNull(rompath, nameof(rompath));
			string modPath = Path.GetFullPath(Path.Combine(EditorPreferences.StormworksAppDataDirectory, "data", "mods", EditorState.ActiveProjectName, rompath));
			string gamePath = Path.GetFullPath(Path.Combine(EditorPreferences.StormworksSteamDirectory, "rom", rompath));
			if (File.Exists(modPath))
			{
				return modPath;
			}
			else if (File.Exists(gamePath))
			{
				return gamePath;
			}
			else
			{
				return null;
			}
		}
		public static string GetRomPath(string fullPath)
		{
			ArgumentNullException.ThrowIfNull(fullPath, nameof(fullPath));
			string normalizedFullPath = Path.GetFullPath(fullPath);
			string modBase = Path.GetFullPath(Path.Combine(EditorPreferences.StormworksAppDataDirectory, "data", "mods", EditorState.ActiveProjectName));
			string gameBase = Path.GetFullPath(Path.Combine(EditorPreferences.StormworksSteamDirectory, "rom"));

			if (normalizedFullPath.StartsWith(modBase))
			{
				return normalizedFullPath[modBase.Length..].TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			}
			else if (normalizedFullPath.StartsWith(gameBase))
			{
				return normalizedFullPath[gameBase.Length..].TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			}
			else
			{
				return null;
			}
		}

		public enum RomLocation
		{
			Mod,
			Game,
			None
		}

		public static Dictionary<int?, string> TreeQualityStrings = new Dictionary<int?, string>()
		{
			[0] = "meshes/trees/fir_tree_lod_2.mesh",
			[1] = "meshes/trees/fir_tree_lod_1.mesh",
			[2] = "meshes/trees/fir_tree.mesh"
		};

		/// <summary>
		/// Checks if the global <paramref name="path"/> is inside the rom directory.
		/// </summary>
		/// <param name="path"></param>
		/// <returns>True if the path is inside a rom directory.</returns>
		public static RomLocation FileIsRomResource(string filepath)
		{
			ArgumentNullException.ThrowIfNull(filepath, nameof(filepath));
			string qualifiedPath = Path.GetFullPath(Path.TrimEndingDirectorySeparator(filepath));
			string modbasePath = Path.GetFullPath(Path.Combine(EditorPreferences.StormworksAppDataDirectory, "data", "mods", EditorState.ActiveProjectName));
			if (qualifiedPath.StartsWith(modbasePath, StringComparison.OrdinalIgnoreCase)) return RomLocation.Mod;
			string gamebasePath = Path.GetFullPath(Path.Combine(EditorPreferences.StormworksSteamDirectory, "rom"));
			if (qualifiedPath.StartsWith(gamebasePath, StringComparison.OrdinalIgnoreCase)) return RomLocation.Game;
			return RomLocation.None;
		}
		public static Aabb CalculateSpatialBounds(Node3D parent, bool omitTopLevel = false, Transform3D boundsOrientation = default)
		{
			Aabb bounds;

			Transform3D tBoundsOrientation;
			if (boundsOrientation != default)
				tBoundsOrientation = boundsOrientation;
			else
				tBoundsOrientation = parent.GlobalTransform;

			if (parent == null)
				return new Aabb(new(-0.2f, -0.2f, -0.2f), new(0.4f, 0.4f, 0.4f));

			Transform3D xfomToTopLevelParentSpace = tBoundsOrientation.AffineInverse() * parent.GlobalTransform;

			if (parent is VisualInstance3D vi)
				bounds = vi.GetAabb();
			else
				bounds = new();
			bounds = xfomToTopLevelParentSpace * bounds;

			foreach (Node child in parent.GetChildren())
			{
				if (child is not Node3D n3d)
					continue;
				if (!(omitTopLevel && n3d.TopLevel))
				{
					Aabb child_bounds = CalculateSpatialBounds(n3d, omitTopLevel, tBoundsOrientation);
					bounds = bounds.Merge(child_bounds);
				}
			}

			return bounds;
		}
		public static Vector3 GetAveragePosition(List<IStormworksLike> nodes)
		{
			var sum = Vector3.Zero;
			foreach (var node in nodes)
			{
				sum += node.GlobalPosition;
			}
			return sum / nodes.Count;
		}
	}
}
