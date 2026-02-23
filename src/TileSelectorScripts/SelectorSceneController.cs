using Godot;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using Mallet.src.Singletons;
using System;

public partial class SelectorSceneController : HBoxContainer
{
    Button BackButton;
    Button ContinueButton;
	[Export] MalletTileSelectController controller;
    public override void _Ready()
    {
        BackButton = (Button)GetNode("backbutton");
        ContinueButton = (Button)GetNode("continuebutton");
        BackButton.Pressed += BackPressed;
        ContinueButton.Pressed += ContinuePressed;
    }
    private void BackPressed()
    {
        GetTree().ChangeSceneToFile("res://src/GodotScenes/start.tscn");
    }
    private void ContinuePressed()
    {
		if (EditorState.LoadedTiles.Count < 1)
		{
			var window = new UserActionWindows.AcceptWindow("You have not selected any tiles!");
			AddChild(window);	
			return;
		}
        GetTree().ChangeSceneToFile("res://src/GodotScenes/editor.tscn");
    }
}
