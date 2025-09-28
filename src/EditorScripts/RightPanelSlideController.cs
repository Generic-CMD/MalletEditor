using Godot;
using System;

public partial class RightPanelSlideController : PanelContainer
{
    //TODO: make this support larger (larderous) screens by multiplying by size of viewport..
    private Vector2 OffScreen = new Vector2(1904, 78);
    private Vector2 OnScreen = new Vector2(1505, 78);
    private float Speed = 0.3f;
    public override void _Ready()
    {
        var Button = GetNode<TextureButton>("HBoxContainer/PanelContainer/TextureButton");
        Button.Toggled += SlideButtonToggled;
    }

    private void SlideButtonToggled(bool toggledOn)
    {
        var Tween = GetTree().CreateTween();
        if (toggledOn)
        {
            Tween.TweenProperty(this, "position", OffScreen, Speed);
        }
        else
        {
            Tween.TweenProperty(this, "position", OnScreen, Speed);
        }
    }
}
