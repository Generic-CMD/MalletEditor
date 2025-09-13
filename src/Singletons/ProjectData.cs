using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Singletons
{
    public sealed class ProjectDataJson
    {

    }
    public sealed class ProjectData
    {
        /*
 * Singleton Initialization 
*/
        private static readonly Lazy<ProjectData> instance = new Lazy<ProjectData>(() => new ProjectData());
        private ProjectData() { }
        public static ProjectData Instance => instance.Value;
        /*
		 * Properties 
		*/
        public ProjectDataJson Data { get; private set; }
        /*
		 * Methods
		*/
        public void LoadFromJson(string path)
        {
            throw new NotImplementedException();
        }
        public void SaveToJson(string path)
        {
            throw new NotImplementedException();
        }
        //TODO: should check exact path within the mod structure, because theoretically a file could be named the same but be in a different folder so it loads the wrong path
        public string StormworksLocalPathExistsInMod(string filepath)
        {
            var filename = filepath.GetFile();

            string ModBasePath = $@"{EditorPreferences.StormworksAppDataDirectory }/data/mods/{EditorState.ActiveProjectName}/";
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
