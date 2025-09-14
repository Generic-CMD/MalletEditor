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
	}
}
