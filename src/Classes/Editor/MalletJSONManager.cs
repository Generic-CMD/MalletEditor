#nullable enable

using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Godot;
using Mallet.src.Classes.Dialogues;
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
		public TreeQualityType? TreeQuality { get; set; }
		public float? EditorBrightness { get; set; }
		public bool? Autosave { get; set; }
		public float? AutosaveInterval { get; set; }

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
		public int? ProjectExplorerH { get; set; }
		public int? ProjectExplorerV { get; set; }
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
				WindowMode = 0,
				ProjectExplorerH = 0,
				ProjectExplorerV = 0
			};
			string EmptyConfigJSON = JsonSerializer.Serialize(NewConfigJSON);
			File.Create(ConfigJSONDirectory).Close();
			File.WriteAllText(ConfigJSONDirectory, EmptyConfigJSON);
		}

		public static void SerializeJSON(string? appdataDir = null, string? steamDir = null, float? horizSens = null, float? vertSens = null, float? camZoom = null, bool? horizInvert = null, bool? vertInvert = null, int? windowMode = null, int? explorerH = null, int? explorerV = null)
		{
			var oldConfig = DeserializeJSON();
			var UpdatedConfigJSON = new ConfigJSON()
			{
				SWAppDataDirectory = appdataDir ?? oldConfig.SWAppDataDirectory,
				SWSteamDirectory = steamDir ?? oldConfig.SWSteamDirectory,
				HorizontalSensitivity = horizSens ?? oldConfig.HorizontalSensitivity,
				VerticalSensitivity = vertSens ?? oldConfig.VerticalSensitivity,
				CameraZoom = camZoom ?? oldConfig.CameraZoom,
				HorizontalInvert = horizInvert ?? oldConfig.HorizontalInvert,
				VerticalInvert = vertInvert ?? oldConfig.VerticalInvert,
				WindowMode = windowMode ?? oldConfig.WindowMode,
				ProjectExplorerH = explorerH ?? oldConfig.ProjectExplorerH,
				ProjectExplorerV = explorerV ?? oldConfig.ProjectExplorerV,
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
		public static void CreateEmptyJSON(string projectName)
		{
			var jsonFilePath = ProjectSettings.GlobalizePath($"user://projects//{projectName}//project.json");
			var NewProjectJSON = new ProjectJSON()
			{
				LastSelectedTiles = new List<string>(),
				TilesSelectedEver = new List<string>(),
				TreeQuality = TreeQualityType.Medium,
				EditorBrightness = 3.14f,
				Autosave = true,
				AutosaveInterval = 2.5f
			};
			string EmptyProjectJSON = JsonSerializer.Serialize(NewProjectJSON);
			File.Create(jsonFilePath).Close();
			File.WriteAllText(jsonFilePath, EmptyProjectJSON);
		}
		//HACK: THERE IS PROBABLY A BETTER WAY TO DO THIS (PASSING EMPTY)!!
		/// <summary>
		/// To leave a parameter unedited, pass (Strings) "" or (Lists) new List<string>() or (floats) null
		/// </summary>
		///
		public static void SerializeJSON(List<string>? currentTiles = null, List<string>? tilesHistory = null, TreeQualityType? quality = null, float? brightness = null, bool? autosave = null, float? autosaveinterval = null)
		{
			var jsonFilePath = ProjectSettings.GlobalizePath($"user://projects//{EditorState.ActiveProjectName}//project.json");
			var EmptyList = new List<string>();
			var oldJSON = DeserializeJSON();
			var UpdatedProjectJSON = new ProjectJSON()
			{
				LastSelectedTiles = currentTiles ?? oldJSON.LastSelectedTiles,
				TilesSelectedEver = tilesHistory ?? oldJSON.TilesSelectedEver,
				TreeQuality = quality ?? oldJSON.TreeQuality,
				EditorBrightness = brightness ?? oldJSON.EditorBrightness,
				Autosave = autosave ?? oldJSON.Autosave,
				AutosaveInterval = autosaveinterval ?? oldJSON.AutosaveInterval,
			};
			string GeneratedProjectJSON = JsonSerializer.Serialize(UpdatedProjectJSON);
			File.WriteAllText(jsonFilePath, GeneratedProjectJSON);
		}
		public static ProjectJSON DeserializeJSON()
		{
			var jsonFilePath = ProjectSettings.GlobalizePath($"user://projects//{EditorState.ActiveProjectName}//project.json");
			GD.Print($"Attempted to find project json at {jsonFilePath}");
			if (!(File.Exists(jsonFilePath)))
			{
				//TODO: Work w/ error handling
				ExceptionDialog.Instance("Failed to open project!", new FileNotFoundException($"Project JSON at attempted {jsonFilePath}"));
			}
			var RawProjectJSON = File.ReadAllText(jsonFilePath);
			return JsonSerializer.Deserialize<ProjectJSON>(RawProjectJSON);
		}
	}
}
