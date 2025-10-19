using Godot;
using Mallet.src.Singletons;
using System.IO;
using System.Linq;

namespace Mallet.src.Static
{
	public static class ProjectResourceResolver
	{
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
