using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Converters;
using System.IO;
public partial class FileHander : PopupMenu
{
    private PopupMenu FileButton;
    private TileCacheGlobal GlobalVariables;
    public enum FileMenuTabs
    {
        save,
        discard,
        returnto
    }
    public override void _Ready()
    {

        GlobalVariables = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        IdPressed += ItemWasPressed;
    }

    private void ItemWasPressed(long id)
    {
        switch(id)
        {
            case (int)FileMenuTabs.save:
                var TileChildren = GetNode<Node3D>("/root/Root/Environment/Tiles/").GetChildren();

                foreach (Node3D Tile in TileChildren)
                {
                    if (Tile.Name == "ocean")
                    {
                        continue;
                    }
                    XDocument GeneratedXDocument = SerializeStormworksObjectModels.SerializeTileToDefinition(Tile);
                    File.WriteAllText($@"{GlobalVariables.UserAppdataFilepath}/data/mods/{GlobalVariables.ActiveProjectName}/data/tiles/{Tile.Name}.xml", IntermediateTileXMLConverter.ToStormworksRepresentation(GeneratedXDocument));

                    XDocument GeneratedTreeDocument = SerializeStormworksObjectModels.SerializeTileTrees(Tile);
                    if (GeneratedTreeDocument != null)
                    {
                        File.WriteAllText($@"{GlobalVariables.UserAppdataFilepath}/data/mods/{GlobalVariables.ActiveProjectName}/data/tiles/{Tile.Name}_instances.xml", IntermediateTileXMLConverter.ToStormworksRepresentation(GeneratedTreeDocument));
                    }
                }
                return;
            case (int)FileMenuTabs.discard:
                return;
            case (int)FileMenuTabs.returnto:
                return;
        }
    }
}
