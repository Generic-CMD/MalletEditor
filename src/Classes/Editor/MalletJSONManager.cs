using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Godot;
using Mallet.src.Singletons;

namespace Mallet.src.Classes.Editor
{
    public class ProjectJSON
    {
        public List<string> LastSelectedTiles { get; set; }
        public List<string> TilesSelectedEver { get; set; }
        public float CameraXSensitivity { get; set; }
        public float CameraYSensitivity { get; set; }
    }
    public class ConfigJSON
    {
        public string SWAppDataDirectory { get; set; }
        public string SWSteamDirectory { get; set; }
    }   

    public static class MalletConfigJSONManager 
    {
        //TODO: Throw an error here if this is not found --> suggest something about running first start(this should never fail anyway, since FS will run if config doesnt exist earlier... but just incase)
        private static string ConfigJSONDirectory = ProjectSettings.GlobalizePath("user://config.json");
        public static void CreateEmptyJSON()
        {
            var NewConfigJSON = new ConfigJSON()
            {
                SWAppDataDirectory = "",
                SWSteamDirectory = ""
            };
            string EmptyConfigJSON = JsonSerializer.Serialize(NewConfigJSON);
            File.Create(ConfigJSONDirectory).Close();
            File.WriteAllText(ConfigJSONDirectory, EmptyConfigJSON);
        }
		//HACK: THERE IS PROBABLY A BETTER WAY TO DO THIS (PASSING EMPTY)!!
		/// <summary>
		/// To leave a parameter unedited, pass (Strings) "" or (Lists) new List<string>() or (floats) Null
		/// </summary>
		public static void SerializeJSON(string StormworksAppDataDirectory, string StormworksSteamDirectory)
        {
            var EmptyString = string.Empty;
            var OldConfigParams = DeserializeJSON();
            var UpdatedConfigJSON = new ConfigJSON()
            {
                SWAppDataDirectory = (StormworksAppDataDirectory != EmptyString) ? StormworksAppDataDirectory : OldConfigParams.SWAppDataDirectory,
                SWSteamDirectory = (StormworksSteamDirectory != EmptyString) ? StormworksSteamDirectory : OldConfigParams.SWSteamDirectory
            };
            string GeneratedConfigJSON = JsonSerializer.Serialize(UpdatedConfigJSON);
            File.WriteAllText(ConfigJSONDirectory, GeneratedConfigJSON);
        }
        public static ConfigJSON DeserializeJSON()
        {
            var RawConfigJSON = File.ReadAllText(ConfigJSONDirectory);
            return JsonSerializer.Deserialize<ConfigJSON>(RawConfigJSON);
        }
    }
    public static class MalletProjectJSONManager
    {
        private static string ProjectJSONDirectory = ProjectSettings.GlobalizePath($"user://projects//{EditorState.ActiveProjectName}//project.json") ;

        public static void CreateEmptyJSON()
        {
            var NewProjectJSON = new ProjectJSON()
            {  
                LastSelectedTiles = new List<string>(),
                TilesSelectedEver = new List<string>(),
                CameraXSensitivity = 0f,
                CameraYSensitivity = 0f
            };
            string EmptyProjectJSON = JsonSerializer.Serialize(NewProjectJSON);
            File.Create(ProjectJSONDirectory).Close();
            File.WriteAllText(ProjectJSONDirectory, EmptyProjectJSON);
        }
		//HACK: THERE IS PROBABLY A BETTER WAY TO DO THIS (PASSING EMPTY)!!
        /// <summary>
        /// To leave a parameter unedited, pass (Strings) "" or (Lists) new List<string>() or (floats) null
        /// </summary>
        ///
        public static void SerializeJSON(List<string> CurrentlySelectedTiles, List<string> TilesSelectedEver, float? CameraXSensitivity, float? CameraYSensitivity)
        {
            var EmptyList = new List<string>();
            var OldProjectParams = DeserializeJSON();
            var UpdatedProjectJSON = new ProjectJSON()
            {
                LastSelectedTiles = (CurrentlySelectedTiles != EmptyList) ? CurrentlySelectedTiles : OldProjectParams.LastSelectedTiles,
                TilesSelectedEver = (TilesSelectedEver != EmptyList) ? TilesSelectedEver : OldProjectParams.TilesSelectedEver,
                //HACK: Will find a better solution for unchanged floats
                CameraXSensitivity = (CameraXSensitivity != null) ? (float)CameraXSensitivity : OldProjectParams.CameraXSensitivity,
                CameraYSensitivity = (CameraXSensitivity != null) ? (float)CameraYSensitivity : OldProjectParams.CameraYSensitivity,

            };
            string GeneratedProjectJSON = JsonSerializer.Serialize(UpdatedProjectJSON);
            File.WriteAllText(ProjectJSONDirectory, GeneratedProjectJSON);
        }
        public static ProjectJSON DeserializeJSON()
        {
			if (!(File.Exists(ProjectJSONDirectory)))
			{
				//TODO: Work w/ error handling
				throw new FileNotFoundException("Project JSON");
			}
            var RawProjectJSON = File.ReadAllText(ProjectJSONDirectory);
            return JsonSerializer.Deserialize<ProjectJSON>(RawProjectJSON);
        }
    }
}
