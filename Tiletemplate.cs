using Godot;
using System;
using System.Collections.Generic;

public partial class Tiletemplate : Panel
{   
    
    Button button;
    ColorRect selectedrect;
    private TileCacheGlobal tileCache;
    private List<string> tilesSelected;
    public override void _Ready()
    {
        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        tilesSelected = tileCache.tilesCache;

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
