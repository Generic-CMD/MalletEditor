using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Singletons;
using System;

public partial class SelectorSceneController : VBoxContainer
{
    Button BackButton;
    Button ContinueButton;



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
        GetTree().ChangeSceneToFile("res://src/GodotScenes/editor.tscn");
    }
}
