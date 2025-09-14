using System;
using System.Collections.Generic;
using Godot;
using Mallet.src.Singletons;

public partial class MalletSelectorTileObject : Panel
{   
    
    Button button;
    ColorRect selectedrect;

    private List<string> tilesSelected;
    public override void _Ready()
    {

        tilesSelected = EditorState.LoadedTiles;

        button = (Button)GetNode("checkbutton");
        selectedrect = (ColorRect)GetNode("selectedrect");
        
        button.Pressed += buttonpressed;



        //button. += buttonpressed;
    }
    public void buttonpressed()
    {
        GD.Print("Checkbox Pressed");
        if (selectedrect.Visible == true)
        {
            selectedrect.Visible = false;
            tilesSelected.Remove(Name);
        }
        else
        {
            selectedrect.Visible = true;
            tilesSelected.Add(Name);
        }
        button.Disabled = false;
    }
    public void ApplySVG(ImageTexture texture)
    {
        TextureRect tileSVG = GetNode<TextureRect>("tilesvg");
        tileSVG.Texture = texture;
    }

}
