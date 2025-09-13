using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Singletons
{
	public class EditorPreferencesJson
	{
        public float CameraXSens { get; set; } = 1;
        public float CameraYSens { get; set; } = 1;
        public string StormworksAppDataDirectory { get; set; }
        public string StormworksSteamDirectory { get; set; }
    }
	public sealed class EditorPreferences
	{
		/*
		 * Singleton Initialization 
		*/
		private static readonly Lazy<EditorPreferences> instance = new Lazy<EditorPreferences>(() => new EditorPreferences());
		private EditorPreferences() { }
		public static EditorPreferences Instance => instance.Value;
		/*
		 * Properties 
		*/
		public EditorPreferencesJson Data { get; private set; }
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
    }
}
