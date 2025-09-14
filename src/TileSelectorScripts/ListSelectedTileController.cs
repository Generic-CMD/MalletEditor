using Godot;
using Mallet.src.Singletons;
using System;
using System.Collections.Generic;

public partial class ListSelectedTileController : ColorRect
{

    private List<string> tilesSelected;
    private Label txtLabel;
    public override void _Ready()
    {
   
        tilesSelected =EditorState.LoadedTiles;
        txtLabel = GetNode<Label>("selectedtiles");
    }
    public override void _Process(double delta)
    {
        string activeString = "";
            foreach (string c in tilesSelected)
                {
                    string newLineS = c + "\n";
                    activeString += newLineS;
                }
        txtLabel.Text = activeString;
    }
}
