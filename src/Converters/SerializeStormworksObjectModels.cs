using System;
using Godot;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Mallet.src.Abstract;

namespace Mallet.src.Converters
{
    internal class SerializeStormworksObjectModels
    {
        public static XDocument CreateEmptyTileDefinition()
        {
            return new(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("definition",
                    new XAttribute("is_island", true),
                    new XAttribute("tile_type", 2),
                    new XElement("meshes"),

                    new XElement("physics_objects"),
                    new XElement("physics_meshes"),
                    new XElement("physics_dynamics"),

                    new XElement("lights_omni"),
                    new XElement("lights_spot"),
                    new XElement("lights_tube"),

                    new XElement("screens"),
                    new XElement("edit_areas"),
                    new XElement("interactables"),

                    new XElement("door_logic_nodes"),
                    new XElement("light_logic_nodes"),
                    new XElement("rotation_logic_nodes"),
                    new XElement("hanger_door_logic_nodes"),
                    new XElement("audio_logic_nodes"),

                    new XElement("tile_markers"),
                    new XElement("mission_zones"),
                    new XElement("dynamic_markers"),

                    new XElement("ladders"),
                    new XElement("perches"),
                    new XElement("fires"),

                    new XElement("train_tracks"),
                    new XElement("volcano_markers"),
                    new XElement("mineral_rocks")
                )
            );
        }

        public static XDocument SerializeTileToDefinition(Node3D TileNode)
        {
            XDocument WorkingTileDefinition = CreateEmptyTileDefinition();
            var TileObjects = TileNode.GetChildren();
            foreach (Node3D Object in TileObjects)
            {
                if (Object is IStormworksSerializable SerializableObject)
                {
                    //serialize meshes 
                    WorkingTileDefinition.Root.Element(SerializableObject.ElementType).Add(SerializableObject.SerializeToXML());
                }
            }

            return WorkingTileDefinition;
        }
    }
}
