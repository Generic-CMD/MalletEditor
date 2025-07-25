using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using Godot;
//using Godot.Collections;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

public partial class Selector : Control
{
    TabContainer root;
    Container SawyerRoot;
    Container MeierRoot;
    Container DonkkRoot;
    Container ArcticRoot;
    Container VolcanicRoot;
    //MarginContainer MiscParent;
    GridContainer MiscRoot;
    Control aridcontainer;
    PackedScene TileTemplate;

    Dictionary<string,Vector2> ActiveDict;

    Dictionary<string, Vector2> DonkkRegistry = new Dictionary<string, Vector2>
    {
        ["03"] = new Vector2(2, 3),
        ["04"] = new Vector2(3, 3),
        ["05"] = new Vector2(4, 3),
        ["06"] = new Vector2(5, 3),
        ["07"] = new Vector2(6, 3),
        ["08"] = new Vector2(7, 3),
        ["09"] = new Vector2(8, 3),
        ["11"] = new Vector2(0, 2),
        ["12"] = new Vector2(1, 2),
        ["13"] = new Vector2(2, 2),
        ["21"] = new Vector2(0, 1),
        ["22"] = new Vector2(1, 1),
        ["23"] = new Vector2(2, 1),
        ["31"] = new Vector2(0, 0),
        ["32"] = new Vector2(1, 0),
        ["33"] = new Vector2(2, 0),
        ["end"] = new Vector2(8, 2),
        ["end_1"] = new Vector2(9, 2),
        ["end_2"] = new Vector2(9, 1)
    };

    Dictionary<string, Vector2> ArcticRegistry = new Dictionary<string, Vector2>()
    {
        ["island_playerbase"] = new Vector2(0,2),
        ["11"] = new Vector2(1, 2),
        ["12_oilrig"] = new Vector2(2, 2),
        ["13"] = new Vector2(3, 2),
        ["21"] = new Vector2(1, 1),
        ["22"] = new Vector2(2, 1),
        ["23"] = new Vector2(3, 1),
        ["31"] = new Vector2(1, 0),
        ["32"] = new Vector2(2, 0),
        ["33"] = new Vector2(3, 0),
    };
    private List<string> tilesSelected;
    private TileCacheGlobal tileCache;
    public override void _Ready()
    {
        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        tilesSelected = tileCache.tilesCache;
        root = (TabContainer)FindChild("TabContainer", true, true);
        SawyerRoot = (Container)root.GetNode("Sawyer");
        MeierRoot = (Container)root.GetNode("Arid");
        DonkkRoot = (Container)root.GetNode("Donkk");
        ArcticRoot = (Container)root.GetNode("Arctic");
        VolcanicRoot = (Container)root.GetNode("Volcanic");
        //MiscParent = (MarginContainer)root.GetNode("Misc");
        MiscRoot = (GridContainer)root.GetNode("Misc");
        aridcontainer = (Control)FindChild("aridcontainer", true, true);
        TileTemplate = GD.Load<PackedScene>("tiletemplate.tscn");
        InitializeTiles(new Vector2(1f,-1f), SawyerRoot);
        root.TabChanged += TabWasChanged;
    }

    private void TabWasChanged(long tab)
    {
        var tabint = (int)tab;
        var prevTitle = root.GetTabTitle(root.GetPreviousTab());
        var prevType = root.GetNode(prevTitle);
        var tabTitle = root.GetTabTitle(tabint);
        var children = prevType.GetChildren();
        //if (prevTitle == "Arid")
        //{
            
        //    children = aridcontainer.GetChildren();
        //    foreach (Node c in children)
        //    {
        //        aridcontainer.RemoveChild(c);
        //        c.QueueFree();
        //    }
        //}
        //else
        //{
        children = prevType.GetChildren();
        foreach (Node c in children)
        {
            prevType.RemoveChild(c);
            c.QueueFree();
        }
        //}

        var tabNew = (Container)root.GetNode(tabTitle);
        tilesSelected.TrueForAll(predicateNil);
        tilesSelected.RemoveAll(predicateNil);
        InitializeTiles(new Vector2(1, -1), tabNew);
        //if (tabTitle == "Arid")
        //{
        //    var contChild = aridcontainer.GetChildren();
        //    Rect2 sizeProp = aridcontainer.GetRect();
        //    foreach (Panel c in contChild)
        //    {
        //        GD.Print($"before {sizeProp}");
        //        var childrenRect = c.GetRect();
        //        GD.Print(childrenRect);
        //        sizeProp = sizeProp.Merge(childrenRect);
        //        GD.Print($"after {sizeProp}");
        //    }
        //    GD.Print(sizeProp.Size);
        //    aridcontainer.CustomMinimumSize = sizeProp.Size;

        //}
    }

    private static bool predicateNil(string s)
    {
        return true;
    }
    private void InitializeTiles(Vector2 multiplier, Container parent)
    {
        var tileSpecifics = "";
        string trimmedTool = parent.TooltipText.Trim();
        var uiLayout = trimmedTool.Split(';');
        var xPos = 0;
        var yPos = 0;
        GD.Print(uiLayout);
        string landmass = uiLayout[0].Trim();
        int start = uiLayout[3].ToInt();
        Vector2 offset = new Vector2(uiLayout[1].ToFloat(), uiLayout[2].ToFloat());

        const string filepath = @"C:\Program Files (x86)\Steam\steamapps\common\Stormworks\rom\data\tiles";
        string[] files = Directory.GetFiles(filepath);

        if (parent.Name == "Donkk")
        {
            ActiveDict = DonkkRegistry;

        }
        if (parent.Name == "Arctic")
        {
            ActiveDict = ArcticRegistry;
        }


        foreach (string file in files)
        {
            var fileName = System.IO.Path.GetFileName(file);
            fileName = fileName.Split('.')[0];
            var fileInfo = fileName.Split('_');
            if (!file.EndsWith(".xml"))
            {
                continue;
            }
            if (file.Contains("instances"))
            {
                continue;
            }
            if (file.Contains("moon_surface"))
            {
                continue;
            }
            if (parent.Name == "Misc")
            {
                if (fileName.Contains("mega_island") || fileName.Contains("arid_island") || fileName.Contains("ice_shelf") || fileName.Contains("island_33") || fileName.Contains("arctic") || fileName.Contains("moon_surface") || fileName.Contains("volcanic"))
                {
                    GD.Print("Continuing");
                    continue;
                }
                

                

                var gridButton = TileTemplate.Instantiate();
                parent.AddChild(gridButton);
                Label gridlabel = (Label)gridButton.GetNode("tilename");
                Panel gridRoot = (Panel)gridButton;

                gridlabel.Text = fileName;
                GD.Print(fileName);
                continue;
            }

            if (parent.Name == "Arctic")
            {
                if (fileName.StartsWith("ice_shelf"))
                {
                    if (fileInfo[2] != null)
                    {
                        yPos = fileInfo[2].ToInt() - 5;
                        GD.Print($"Chud Iceberg: {fileName}");
                    }
                    try 
                    {
                        xPos = fileInfo[4].ToInt()*2 + 8;
                    }
                    catch (IndexOutOfRangeException e)
                    {
                        xPos = 6;
                    }
                    tileSpecifics = fileName;
                    goto Registered;
                }

            }
            if (!file.Contains(landmass))
            {
                continue;
            }

            if ((parent.Name == "Donkk") || (parent.Name == "Arctic"))
            {
                foreach(var (key,value) in ActiveDict)
                {
                    if (fileName.EndsWith(key))
                    {
                        xPos = (int)value.X;
                        yPos = (int)value.Y;
                        
                        tileSpecifics = fileName;
                        GD.Print($"{fileName},{xPos},{yPos}");
                        goto Registered;

                    }
                }
            }

            if (!int.TryParse(fileInfo[start], out xPos) || !int.TryParse(fileInfo[start + 1], out yPos))
            {
                GD.PrintErr($"X or Y position in filename is missing in {fileName}.");
                continue;
            }

            tileSpecifics = $"{xPos}_{yPos}";
            Registered:

            var tempButton = TileTemplate.Instantiate();
            parent.AddChild(tempButton);

            tempButton.Name = $"{fileName}\n";
            Label tilelabel = (Label)tempButton.GetNode("tilename");
            Panel tileRoot = (Panel)tempButton;
            tilelabel.Text = tileSpecifics;
            var adjustedPos = new Vector2(xPos * tileRoot.Size.X* multiplier.X + offset.X, yPos * tileRoot.Size.Y*multiplier.Y + offset.Y);
            tileRoot.Position = adjustedPos;
        }
    }
}
