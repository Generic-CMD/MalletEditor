using Godot;
using Mallet.src.Abstract;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using SystemArray = System.Array;
using System.Xml.Linq;
using System.IO;
using Mallet.src.Converters;
public partial class MenuBarHandler : MenuBar
{
    private PopupMenu FileButton;
    private TileCacheGlobal GlobalVariables;
    public override void _Ready()
    {

        GlobalVariables = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        FileButton = GetNode<PopupMenu>("FileButton");
        FileButton.IdPressed += ItemWasPressed;
    }

    private void ItemWasPressed(long id)
    {
        if (id != 1)
        {
            return;
        }
        var TileChildren = GetNode<Node3D>("/root/Root/Environment/Tiles/").GetChildren();

        foreach (Node3D Tile in TileChildren)
        {
            if (Tile.Name == "ocean")
            {
                continue;
            }
            XDocument GeneratedXDocument = SerializeStormworksObjectModels.SerializeTileToDefinition(Tile);
            File.WriteAllText($@"{GlobalVariables.UserAppdataFilepath}/data/mods/{GlobalVariables.ActiveProjectName}/data/tiles/{Tile.Name}.xml", IntermediateTileXMLConverter.toStormworksRepresentation(GeneratedXDocument));
        }
        
    }
}
