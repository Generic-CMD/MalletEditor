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

    //public class AssetJSON
    //{
    //    public string AssetType { get; set; }
    //    public string AssetName { get; set; }
    //    public string AssetDirectory { get; set; }
    //}

    //public static class MalletAssetJSONManager
    //{
    //    //TODO: Throw an error here if this is not found --> suggest something about running first start(this should never fail anyway, since FS will run if config doesnt exist earlier... but just incase)
    //    private static string AssetJSONDirectory = ProjectSettings.GlobalizePath($"user://Projects//{EditorState.ActiveProjectName}//assets");
    //    public static void CreateEmptyJSON(string AssetName)
    //    {
    //        var NewAssetJSON = new AssetJSON()
    //        {
    //            AssetType = "",
    //            AssetName = "",
    //            AssetDirectory = ""
    //        };
    //        string EmptyConfigJSON = JsonSerializer.Serialize(AssetJSONDirectory);
    //        var NewJSONPath = $"{AssetJSONDirectory}//{AssetName}.json";

    //        File.Create(NewJSONPath).Close();
    //        File.WriteAllText(NewJSONPath, EmptyConfigJSON);
    //    }
    //    public static AssetJSON SerializeJSON(string AssetType, string AssetName, string AssetDirectory)
    //    {
    //        var NewJSONPath = $"{AssetJSONDirectory}//{AssetName}.json";
    //        var EmptyString = string.Empty;
    //        var UpdatedAssetJSON = new AssetJSON()
    //        {
    //            AssetType = AssetType,
    //            AssetName = AssetName,
    //            AssetDirectory = AssetDirectory
    //        };
    //        string GeneratedAssetJSON = JsonSerializer.Serialize(UpdatedAssetJSON);
    //        File.WriteAllText(NewJSONPath, GeneratedAssetJSON);
    //        return UpdatedAssetJSON;
    //    }
    //    public static AssetJSON DeserializeJSON(string AssetName)
    //    {
    //        var NewJSONPath = $"{AssetJSONDirectory}//{AssetName}.json";
    //        var RawAssetJSON = File.ReadAllText(NewJSONPath);
    //        return JsonSerializer.Deserialize<AssetJSON>(RawAssetJSON);
    //    }
    //}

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
            var RawProjectJSON = File.ReadAllText(ProjectJSONDirectory);
            return JsonSerializer.Deserialize<ProjectJSON>(RawProjectJSON);
        }
    }
}
