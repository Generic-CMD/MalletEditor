using Godot;
using System;

public partial class SceneController : VBoxContainer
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
        GetTree().ChangeSceneToFile("start.tscn");
    }
    private void ContinuePressed()
    {
        GetTree().ChangeSceneToFile("editor.tscn");
    }
}
