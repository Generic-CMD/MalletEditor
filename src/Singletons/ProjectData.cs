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
		//TODO: PROJECT NAME NEEDS TO BE VALIDATED TO NOT INCLUDE BAD CHARACTERS
		public string Name { get; set; }
		public List<string> SelectedTiles { get; set; }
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
		public string StormworksLocalPathExistsInMod(string romFilePath)
		{
			var baseFileName = romFilePath.GetFile();
			string ModBasePath = $@"{EditorPreferences.Instance.Data.StormworksAppDataDirectory}/data/mods/{Data.Name}/";
			if (!Path.Exists(ModBasePath))
			{
				return romFilePath;
			}
			string modDirectoryFilePath = Directory.GetFiles(ModBasePath, baseFileName, SearchOption.AllDirectories).FirstOrDefault();
			if (modDirectoryFilePath == null)
			{
				return romFilePath;
			}
			else
			{
				return modDirectoryFilePath;
			}
		}
	}
}
