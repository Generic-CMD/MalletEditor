using Godot;
using System;

public partial class EditorSceneController : OptionButton
{
    private enum EditorSceneStates
    {
        Main,
        AssetEditor
    }
    public override void _Ready()
    {
        ItemSelected += NewStateSelected;
    }
    public void NewStateSelected(long index)
    {
        switch (index)
        {
            case ((int)EditorSceneStates.AssetEditor):
                GetTree().ChangeSceneToFile("asseteditor.tscn");
                break;
        }
    }
}
