using Godot;
using System;

public partial class SelectedProjectHeader : RichTextLabel
{
    TileCacheGlobal GlobalVariables;
    public override void _Ready()
    {
        GlobalVariables = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        Text = $"Project Selected: {GlobalVariables.ActiveProjectName}";
    }
}
