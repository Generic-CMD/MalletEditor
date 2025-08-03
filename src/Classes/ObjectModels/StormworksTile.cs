using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Abstract;

namespace Mallet.src.Classes.ObjectModels
{
    /// <summary>
    /// Creates a new tile. This has special handling because its position is relative to the world.
    /// </summary>
    public partial class StormworksTile : Node3D
    {    
        public StormworksTile()
        {
            SetNotifyLocalTransform(true);
        }

        public void PositionTileByFile(string Filename)
        {
            int TileLocationBaseIndex; // will help to parse positions when placing tile (assuming there is no manual override)
            //Edgecase handling since the devs naming conventions are difficult to parse consistantly, if at all:
            if (Filename.Contains("Volcanic"))
            {
                TileLocationBaseIndex = 1;
            }
            else
            {
                TileLocationBaseIndex = 2;
            }

            string[] TilePositionInfo = Filename.Split("_");
            Vector2 RelativeTileOffset = new Vector2(float.Parse(TilePositionInfo?[TileLocationBaseIndex] ?? "0"), float.Parse(TilePositionInfo?[TileLocationBaseIndex+1] ?? "0"));
            Position = new Vector3(RelativeTileOffset.X*1000,0, RelativeTileOffset.Y*1000);
        }
    }

    
}
