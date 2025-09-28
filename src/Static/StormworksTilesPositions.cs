using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Static
{
    public static class StormworksTilesPositions
    {
        public static List<string> PotentialLandmasses = new List<string>()
        {
            "mega_island","arid_island", "island_33", "volcanic", "arctic_tile", "moon", "island_42_volcano_tile" // Moon is here right now because i want it exempted, no need to edit moon for most people (Im too lazy to implement it..)
        };

        public static Dictionary<string, Vector2> ArcticTilePositions = new Dictionary<string, Vector2>()
        {
            // main arctic island
            ["arctic_island_playerbase"] = new Vector2(0,0),

            ["arctic_tile_11"] = new Vector2(1, 0),
            ["arctic_tile_12_oilrig"] = new Vector2(2, 0),
            ["arctic_tile_13"] = new Vector2(3, 0),


            ["arctic_tile_21"] = new Vector2(1, 1),
            ["arctic_tile_22"] = new Vector2(2, 1),
            ["arctic_tile_23"] = new Vector2(3, 1),

            ["arctic_tile_31"] = new Vector2(1, 2),
            ["arctic_tile_32"] = new Vector2(2, 2),
            ["arctic_tile_33"] = new Vector2(3, 2),

            ["arctic_island_survey"] = new Vector2(5, 0),
            ["arctic_island_shipbreaking"] = new Vector2(5, 1),
            ["arctic_island_oil_refinery"] = new Vector2(5, 2),

            // volcanic island in the arctic 
            ["island_42_volcano_tile_11"] = new Vector2(8,0),
            ["island_42_volcano_tile_12"] = new Vector2(9, 0),
            ["island_42_volcano_tile_13"] = new Vector2(10, 0),

            ["island_42_volcano_tile_21"] = new Vector2(8, 1),
            ["island_42_volcano_tile_22"] = new Vector2(9, 1),
            ["island_42_volcano_tile_23"] = new Vector2(10, 1),

            ["island_42_volcano_tile_31"] = new Vector2(8, 2),
            ["island_42_volcano_tile_32"] = new Vector2(9, 2),
            ["island_42_volcano_tile_33"] = new Vector2(10, 2)


        };

        public static Dictionary<string, Vector2> DonkkTilePositions = new Dictionary<string, Vector2>()
        {
            ["island_33_tile_03"] = new Vector2(2, 0),
            ["island_33_tile_04"] = new Vector2(3, 0),
            ["island_33_tile_05"] = new Vector2(4, 0),
            ["island_33_tile_06"] = new Vector2(5, 0),
            ["island_33_tile_07"] = new Vector2(6, 0),
            ["island_33_tile_08"] = new Vector2(7, 0),
            ["island_33_tile_09"] = new Vector2(8, 0),

            ["island_33_tile_11"] = new Vector2(0, 1),
            ["island_33_tile_12"] = new Vector2(1, 1),
            ["island_33_tile_13"] = new Vector2(2, 1),
            ["island_33_tile_end"] = new Vector2(8, 1),
            ["island_33_tile_end_1"] = new Vector2(9, 1),

            ["island_33_tile_21"] = new Vector2(0, 2),
            ["island_33_tile_22"] = new Vector2(1, 2),
            ["island_33_tile_23"] = new Vector2(2, 2),
            ["island_33_tile_end_2"] = new Vector2(9, 2),

            ["island_33_tile_31"] = new Vector2(0, 3),
            ["island_33_tile_32"] = new Vector2(1, 3),
            ["island_33_tile_33"] = new Vector2(2, 3),


        };


        public static Vector2 DeriveRelativeTilePosition(string FileName)
        {
            if (FileName == null) throw new ArgumentNullException(nameof(FileName));
            var SplitFile = SplitTileName(FileName);
            if (FileName.Contains("island_33"))
            {
                var DonkkTiles = DonkkTilePositions;
                if (!DonkkTiles.ContainsKey(FileName))
                {
                    return new Vector2(int.Parse(SplitFile[3]), int.Parse(SplitFile[4]));
                }
                else
                { 
                    return DonkkTiles[FileName];
                }
            }
            else if (FileName.Contains("arctic") || FileName.Contains("island_42"))
            {
                var ArcticTiles = ArcticTilePositions;
                if (!ArcticTiles.ContainsKey(FileName))
                {
                    GD.Print($"Filename {FileName} NOT found in arctic dict");
                    return new Vector2(int.Parse(SplitFile[1]), int.Parse(SplitFile[2]));
                }
                else
                {
                    GD.Print($"Filename {FileName} WAS found in arctic dict");
                    return ArcticTiles[FileName];
                }
            }
            else if (FileName.Contains("mega_island") || FileName.Contains("arid_island"))
            {

                return new Vector2(int.Parse(SplitFile[2]), int.Parse(SplitFile[3]));
            }
            else if (FileName.Contains("volcanic"))
            {
                SplitFile = SplitTileName(FileName);
                return new Vector2(int.Parse(SplitFile[1]), int.Parse(SplitFile[2]));
            }
            else
                return new Vector2(0, 0);
        }

        public static string[] SplitTileName(string FileName)
        {
            var FileSplit = FileName.Split('_');
            return FileSplit;
        }
        public static bool TileIsPresentInMajorLandmass(string FileName)
        {
            if (DonkkTilePositions.ContainsKey(FileName) || ArcticTilePositions.ContainsKey(FileName))
            {
                return true;
            }
            else
            {
                foreach (string i in PotentialLandmasses)
                {
                    if (FileName.Contains(i))
                    {
                        return true;
                    }
                }
                return false;
            }
        }
    }
}
