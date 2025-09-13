using System;
using System.IO;
using System.Xml.Linq;
using Godot;
using Mallet.src.Converters;
using Mallet.src.Singletons;
public partial class FileHander : PopupMenu
{
    private PopupMenu FileButton;

    public enum FileMenuTabs
    {
        save,
        discard,
        returnto,
        settings
    }
    public override void _Ready()
    {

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
                    File.WriteAllText($@"{EditorPreferences.StormworksAppDataDirectory }/data/mods/{EditorState.ActiveProjectName}/data/tiles/{Tile.Name}.xml", IntermediateTileXMLConverter.ToStormworksRepresentation(GeneratedXDocument));

                    XDocument GeneratedTreeDocument = SerializeStormworksObjectModels.SerializeTileTrees(Tile);
                    if (GeneratedTreeDocument != null)
                    {
                        File.WriteAllText($@"{EditorPreferences.StormworksAppDataDirectory }/data/mods/{EditorState.ActiveProjectName}/data/tiles/{Tile.Name}_instances.xml", IntermediateTileXMLConverter.ToStormworksRepresentation(GeneratedTreeDocument));
                    }
                }
                return;
            case (int)FileMenuTabs.discard:
                return;
            case (int)FileMenuTabs.returnto:
                return;
            case (int)FileMenuTabs.settings:
                var SettingsContainer = GetNode<CanvasLayer>("/root/Root/EditorSettings");
                SettingsContainer.Visible = !SettingsContainer.Visible;
                return;

        }
    }
}
