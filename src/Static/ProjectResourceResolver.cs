using Godot;
using Mallet.src.Singletons;
using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Mallet.src.Static
{
	public static class ProjectResourceResolver
	{
		/// <summary>
		/// Resolves the rom-relative (i.e: /rom/meshes/ex.mesh) path to a global path that exists either in the stormworks directory or mod directory
		/// Note: This will ALWAYS prefer the mod folder over the stormworks directory to avoid conflict.
		/// </summary>
		/// <param name="filepath">The rom-relative path</param>
		/// <returns>
		/// The global path of the rom-relative path, or Null if it doesn't exist.
		/// </returns>
		/// 
		public static string ResolveRomPath(string filepath)
		{
			ArgumentNullException.ThrowIfNull(filepath,nameof(filepath));
			string modPath = $"{EditorPreferences.StormworksAppDataDirectory}/data/mods/{EditorState.ActiveProjectName}/{filepath}";
			string gamePath = $"{EditorPreferences.StormworksSteamDirectory}/rom/{filepath}";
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
		/// <summary>
		/// Checks if the global <paramref name="path"/> is inside a rom directory.
		/// </summary>
		/// <param name="path"></param>
		/// <returns>True if the path is inside a rom directory.</returns>
		public static string FilePathExistsInMod(string filepath)
		{
			var filename = filepath.GetFile();

			string ModBasePath = $@"{EditorPreferences.StormworksAppDataDirectory}/data/mods/{EditorState.ActiveProjectName}/";
			var file = Directory.GetFiles(ModBasePath, filename, SearchOption.AllDirectories).FirstOrDefault();
			if (file == null)
			{
				return filepath;
			}
			else
			{
				return file;
			}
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
	}
}
