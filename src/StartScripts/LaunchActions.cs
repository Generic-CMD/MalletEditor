using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Static;

namespace Mallet.src.StartScripts
{
	[GlobalClass]
	public partial class LaunchActions : Node
	{
		public override void _Ready()
		{
			var userPreferences = MalletConfigJSONManager.DeserializeJSON();
			WindowSizeResolver.InterpretWindowMode(GetWindow(), (int)userPreferences.WindowMode);
		}
	}
}
