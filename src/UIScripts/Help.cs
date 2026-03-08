using System;
using Godot;
using Mallet.src.Classes.Resources;

public partial class Help : PopupMenu
{
	private enum Options
	{
		Keybinds,
		Common,
		Other
	}

	public override void _Ready()
	{
		IdPressed += HandleRequest;
	}

	private void HandleRequest(long id)
	{
		var option = (Options)id;
		switch (option)
		{
			case Options.Keybinds:
				var window = GodotResourceServer.Get<PackedScene>("res://src/GodotScenes/KeybindWindow.tscn").Instantiate();
				GetTree().Root.AddChild(window);
				break;
		}

	}
}
