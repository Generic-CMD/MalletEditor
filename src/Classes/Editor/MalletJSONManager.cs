#nullable enable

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

	public enum TreeQualityType
	{
		Low,
		Medium,
		High
	}
	public enum TreeModelType
	{
		Normal,
		Snow,
		Custom
	}

	public class ProjectJSON
    {
        public List<string>? LastSelectedTiles { get; set; }
        public List<string>? TilesSelectedEver { get; set; }
		public float? CullStartDistance { get; set; }
		public TreeQualityType? TreeQuality { get; set; }
		public TreeModelType? TreeModel { get; set; }
    }
    public class ConfigJSON
    {
        public string? SWAppDataDirectory { get; set; }
        public string? SWSteamDirectory { get; set; }
		public float? HorizontalSensitivity { get; set; }
		public float? VerticalSensitivity { get; set; }
		public float? CameraZoom { get; set; }
		public bool? HorizontalInvert { get; set; }
		public bool? VerticalInvert { get; set; }

		public int? WindowMode { get; set; }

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
                SWSteamDirectory = "",
				HorizontalSensitivity = 15,
				VerticalSensitivity = 15,
				CameraZoom = 10,
				HorizontalInvert = false,
				VerticalInvert = false,
				WindowMode = 0
            };
            string EmptyConfigJSON = JsonSerializer.Serialize(NewConfigJSON);
            File.Create(ConfigJSONDirectory).Close();
            File.WriteAllText(ConfigJSONDirectory, EmptyConfigJSON);
        }

		public static void SerializeJSON(string? appdataDir = null, string? steamDir = null, float? horizSens = null, float? vertSens = null, float? camZoom = null, bool? horizInvert = null, bool? vertInvert = null, int? windowMode = null)
        {
            var oldConfig = DeserializeJSON();
            var UpdatedConfigJSON = new ConfigJSON()
            {
				SWAppDataDirectory = appdataDir ?? oldConfig.SWAppDataDirectory,
				SWSteamDirectory = steamDir ?? oldConfig.SWSteamDirectory,
				HorizontalSensitivity = horizSens ?? oldConfig.HorizontalSensitivity,
				VerticalSensitivity =  vertSens ?? oldConfig.VerticalSensitivity,
				CameraZoom = camZoom ?? oldConfig.CameraZoom,
				HorizontalInvert = horizInvert ?? oldConfig.HorizontalInvert,
				VerticalInvert = vertInvert ?? oldConfig.VerticalInvert,
				WindowMode = windowMode ?? oldConfig.WindowMode

            };
            string generatedConfigJSON = JsonSerializer.Serialize(UpdatedConfigJSON);
            File.WriteAllText(ConfigJSONDirectory, generatedConfigJSON);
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
				CullStartDistance = 1500f, 
				TreeQuality = TreeQualityType.Medium,
				TreeModel = TreeModelType.Normal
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
        public static void SerializeJSON(List<string>? currentTiles = null, List<string>? tilesHistory = null, float? cullStart = null, TreeQualityType? quality = null, TreeModelType? model = null)
        {
            var EmptyList = new List<string>();
            var oldJSON = DeserializeJSON();
            var UpdatedProjectJSON = new ProjectJSON()
            {
				LastSelectedTiles = currentTiles ?? oldJSON.LastSelectedTiles,
				TilesSelectedEver = tilesHistory ?? oldJSON.TilesSelectedEver,
				CullStartDistance = cullStart ?? oldJSON.CullStartDistance,	
				TreeQuality = quality ?? oldJSON.TreeQuality,
				TreeModel = model ?? oldJSON.TreeModel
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
