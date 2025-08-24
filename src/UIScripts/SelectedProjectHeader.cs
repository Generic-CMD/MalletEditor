using System;
using Godot;
using Mallet.src.Singletons;

public partial class SelectedProjectHeader : RichTextLabel
{

    public override void _Ready()
    {
        Text = $"Project Selected: {GlobalVariables.ActiveProjectName}";
    }
}
