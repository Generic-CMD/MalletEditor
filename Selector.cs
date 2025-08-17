using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Converters;

//using Godot.Collections;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

public partial class Selector : Control
{
    TabContainer root;
    Container SawyerRoot;
    Node GlobalTabSelected;
    Vector2 mPosOnSelect;
    Rect2 dragBox;
    ColorRect dragUI;
    Container MeierRoot;
    Container DonkkRoot;
    Container ArcticRoot;
    Container VolcanicRoot;
    //MarginContainer MiscParent;
    GridContainer MiscRoot;
    Control aridcontainer;
    PackedScene TileTemplate;

    Dictionary<string, Vector2> ActiveDict;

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
        ["island_playerbase"] = new Vector2(0, 2),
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
    public string ProjectsDir = ProjectSettings.GlobalizePath("user://projects//");
    public override void _Input(InputEvent @event)
    {
        //var mousepos = GetViewport().GetMousePosition();

        if (Input.IsActionJustPressed("group_select"))
        {
            mPosOnSelect = GetViewport().GetMousePosition();
            dragUI = new ColorRect();
            AddChild(dragUI);
            dragUI.Color = new Color(0.1f, 0.45f, 0.8f, 0.35f);
            GD.Print("dragUI: Just Pressed");

        }
        if (Input.IsActionPressed("group_select"))
        {
            Vector2 activePos = GetViewport().GetMousePosition();
            float x = MathF.Min(activePos.X, mPosOnSelect.X);
            float y = MathF.Min(activePos.Y, mPosOnSelect.Y);
            dragUI.Position = new Vector2(x,y);

            dragUI.Size = new Vector2(MathF.Abs(activePos.X - mPosOnSelect.X), MathF.Abs(activePos.Y - mPosOnSelect.Y));

            dragBox = dragUI.GetRect();

            GD.Print($"dragUI: Dragging ... Rect: {dragBox}");
        }
        if (Input.IsActionJustReleased("group_select"))
        {
            dragUI.QueueFree();
            GD.Print("dragUI: Just Released");
            CheckMassSelection(dragBox);
        }
    }
    FileInteractionCheck FileCheckObject;
    public override void _Ready()
    {

        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        FileCheckObject = GetNode<FileInteractionCheck>("/root/Root/FileInteractionCheck");
        tilesSelected = tileCache.tilesCache;
        root = (TabContainer)FindChild("TabContainer", true, true);
        SawyerRoot = (Container)root.GetNode("Sawyer");
        GlobalTabSelected = SawyerRoot;
        MeierRoot = (Container)root.GetNode("Arid");
        DonkkRoot = (Container)root.GetNode("Donkk");
        ArcticRoot = (Container)root.GetNode("Arctic");
        VolcanicRoot = (Container)root.GetNode("Volcanic");
        //MiscParent = (MarginContainer)root.GetNode("Misc");
        MiscRoot = root.GetNode("Misc").GetNode<GridContainer>("Misc");
        aridcontainer = (Control)FindChild("aridcontainer", true, true);
        TileTemplate = GD.Load<PackedScene>("tiletemplate.tscn");


        InitializeTiles(new Vector2(1f, -1f), SawyerRoot);


        SawyerRoot.SetMeta("Initialized", true);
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
        //children = prevType.GetChildren();
        //foreach (Node c in )
        //{
        //    prevType.RemoveChild(c);
        //    c.QueueFree();
        //}
        //}
        children = prevType.GetChildren();
        foreach (Panel c in children)
        {
            Tiletemplate tileScript = c as Tiletemplate;
            Button tileButton = c.GetNode<Button>("checkbutton");
            if (tileButton.ButtonPressed)
            {
                tileScript.buttonpressed();
                tileButton.ButtonPressed = false;
            }   
        }

        var tabNew = (Container)root.GetNode(tabTitle);
        GlobalTabSelected = tabNew;
        if (tabint == 5)
        {
            tabNew = tabNew.GetNode<GridContainer>("Misc");
        }

        tilesSelected.TrueForAll(predicateNil);
        tilesSelected.RemoveAll(predicateNil);
        if (!(bool)tabNew.GetMeta("Initialized"))
        {
            tabNew.SetMeta("Initialized", true);
            //this is all very ugly special handling for misc tiles, will be resolved eventually with some new classes


            InitializeTiles(new Vector2(1, -1), tabNew);
        }
        else
        {
            return;
        }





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


    //private Task InitializeTiles(Vector2 multiplier, Container parent)
    //{
    //    string trimmedTool = parent.TooltipText.Trim();
    //    var uiLayout = trimmedTool.Split(';');
    //    const string filepath = @"C:\Program Files (x86)\Steam\steamapps\common\Stormworks\rom\data\tiles\";
    //    string landmass = uiLayout[0].Trim();
    //    int start = uiLayout[3].ToInt();
    //    Vector2 offset = new Vector2(uiLayout[1].ToFloat(), uiLayout[2].ToFloat());

    //    if (parent.Name == "Donkk")
    //        ActiveDict = DonkkRegistry;
    //    else if (parent.Name == "Arctic")
    //        ActiveDict = ArcticRegistry;

    //    string[] files = Directory.GetFiles(@"C:\Program Files (x86)\Steam\steamapps\common\Stormworks\rom\data\tiles");

    //    return Task.Run(() =>
    //    {
    //        Parallel.ForEach(files, file =>
    //        {
    //            if (!file.EndsWith(".xml") || file.Contains("instances") || file.Contains("moon_surface"))
    //                return;

    //            string fileName = Path.GetFileNameWithoutExtension(file);
    //            string[] fileInfo = fileName.Split('_');

    //            int xPos = 0;
    //            int yPos = 0;
    //            string tileSpecifics = "";

    //            if (parent.Name == "Misc")
    //            {
    //                if (fileName.Contains("mega_island") || fileName.Contains("arid_island") || fileName.Contains("ice_shelf") ||
    //                    fileName.Contains("island_33") || fileName.Contains("arctic") || fileName.Contains("moon_surface") || fileName.Contains("volcanic"))
    //                {
    //                    return;
    //                }

    //                var texture = StormworksMapBinConverter.FromFile($"{filepath}{fileName}_map_geometry.bin");
    //                texture.SetSizeOverride(new Vector2I(67, 67));
    //                CallDeferred(nameof(ApplyTileToScene), fileName, texture, fileName, 0, 0, parent, offset, multiplier);
    //                return;
    //            }

    //            if (parent.Name == "Arctic" && fileName.StartsWith("ice_shelf"))
    //            {
    //                if (fileInfo.Length >= 5)
    //                {
    //                    yPos = fileInfo[2].ToInt() - 5;
    //                    try { xPos = fileInfo[4].ToInt() * 2 + 8; } catch { xPos = 6; }

    //                    tileSpecifics = fileName;
    //                }
    //            }
    //            else if (!file.Contains(landmass))
    //            {
    //                return;
    //            }
    //            else if (ActiveDict != null)
    //            {
    //                foreach (var (key, value) in ActiveDict)
    //                {
    //                    if (fileName.EndsWith(key))
    //                    {
    //                        xPos = (int)value.X;
    //                        yPos = (int)value.Y;
    //                        tileSpecifics = fileName;
    //                        break;
    //                    }
    //                }
    //            }

    //            if (tileSpecifics == "")
    //            {
    //                if (!int.TryParse(fileInfo[start], out xPos) || !int.TryParse(fileInfo[start + 1], out yPos))
    //                {
    //                    GD.PrintErr($"X or Y position in filename is missing in {fileName}.");
    //                    return;
    //                }
    //                tileSpecifics = $"{xPos}_{yPos}";
    //            }

    //            try
    //            {
    //                var texture = StormworksMapBinConverter.FromFile($"{filepath}{fileName}_map_geometry.bin");
    //                texture.SetSizeOverride(new Vector2I(67, 67));

    //                CallDeferred(nameof(ApplyTileToScene), fileName, texture, tileSpecifics, xPos, yPos, parent, offset, multiplier);
    //            }
    //            catch (Exception e)
    //            {
    //                GD.PrintErr($"Failed to load texture for {file}: {e.Message}");
    //            }
    //        });
    //    });
    //}

    //public void ApplyTileToScene(string fileName, ImageTexture texture, string tileSpecifics, int xPos, int yPos, Container parent, Vector2 offset, Vector2 multiplier)
    //{
    //    var tempButton = TileTemplate.Instantiate();
    //    parent.AddChild(tempButton);

    //    tempButton.Name = $"{fileName}";
    //    Label tilelabel = (Label)tempButton.GetNode("tilename");
    //    Panel tileRoot = (Panel)tempButton;

    //    tilelabel.Text = tileSpecifics;

    //    tileRoot.Position = new Vector2(xPos * tileRoot.Size.X * multiplier.X + offset.X, yPos * tileRoot.Size.Y * multiplier.Y + offset.Y);

    //    tileRoot.CallDeferred("ApplySVG", texture);
    //    CheckForPreviousTiles(tempButton);

    //}


    private async Task InitializeTiles(Vector2 multiplier, Container parent)
    {
        GD.Print("Tile Selector Screen Loader Initialized for " + parent);
        var tileSpecifics = "";
        string trimmedTool = parent.TooltipText.Trim();
        var uiLayout = trimmedTool.Split(';');
        var xPos = 0;
        var yPos = 0;
        GD.Print(uiLayout);
        string landmass = uiLayout[0].Trim();
        int start = uiLayout[3].ToInt();
        Vector2 offset = new Vector2(uiLayout[1].ToFloat(), uiLayout[2].ToFloat());

        string filepath = @$"{tileCache.SteamAppFilepath}\rom\data\tiles";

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
            GD.Print("Attempting to load in selector file" + file);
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
            GD.Print("ParentName" + parent.Name);
            if (parent.Name == "Misc")
            {
                GD.Print("Parnt name misc");
                if (fileName.Contains("mega_island") || fileName.Contains("arid_island") || fileName.Contains("ice_shelf") || fileName.Contains("island_33") || fileName.Contains("arctic") || fileName.Contains("moon_surface") || fileName.Contains("volcanic"))
                {
                    GD.Print("Continuing");
                    continue;
                }
                var gridButton = TileTemplate.Instantiate();
                parent.AddChild(gridButton);
                Label gridlabel = (Label)gridButton.GetNode("tilename");
                Panel gridRoot = (Panel)gridButton;
                gridButton.Name = fileName;

                gridlabel.Text = fileName;
                GD.Print(fileName);

                var GeneratedPath2 = ProjectSettings.GlobalizePath($@"{tileCache.SteamAppFilepath}/rom/data/tiles/{fileName}_map_geometry.bin");
                var CheckedPath2 = FileCheckObject.CheckExistanceInMod(GeneratedPath2);
                GD.Print(CheckedPath2);

                Task.Run(() => { MapBinInitializer(gridButton, CheckedPath2); });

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
                        xPos = fileInfo[4].ToInt() * 2 + 8;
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
                foreach (var (key, value) in ActiveDict)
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

            var tempButton = TileTemplate.Instantiate<Panel>();
            parent.AddChild(tempButton);

            tempButton.Name = $"{fileName}";
            Label tilelabel = (Label)tempButton.GetNode("tilename");

            tilelabel.Text = tileSpecifics;
            CheckForPreviousTiles(tempButton);
            //Task mapBinTask = Task.Run(MapBinInitializer(tempButton, fileName));

            var GeneratedPath = ProjectSettings.GlobalizePath($@"{tileCache.SteamAppFilepath}/rom/data/tiles/{fileName}_map_geometry.bin");

            var CheckedPath = FileCheckObject.CheckExistanceInMod(GeneratedPath);

            Task mapBinTask = Task.Run(() => { MapBinInitializer(tempButton, CheckedPath); });
            GD.Print(CheckedPath);
            var adjustedPos = new Vector2(xPos * tempButton.Size.X * multiplier.X + offset.X, yPos * tempButton.Size.Y * multiplier.Y + offset.Y);
            tempButton.Position = adjustedPos;
            

        }
    }

    private void MapBinInitializer(Node tempButton, string CheckedPath)
    {
        ImageTexture mapgeo = StormworksMapBinConverter.FromFile(CheckedPath);
        mapgeo.SetSizeOverride(new Vector2I(67, 67));
        //TextureRect tileSVG = tempButton.CallDeferred("GetNode", "tilesvg");
        tempButton.CallDeferred("ApplySVG", mapgeo);
        return;
    }


    private void CheckMassSelection(Rect2 selectionRect)
    {
        var children = GlobalTabSelected.GetChildren();
        foreach (Node child in children)
        {
            //if (child.GetType() != typeof(Panel))
            //{
            //    continue;
            //}

            var PanelChild = (Panel)child;
            Rect2 childRect = PanelChild.GetRect();
            GD.Print($"Child Rect: {childRect}");
            if (selectionRect.Intersects(childRect))
            {
                Button button = child.GetNode<Button>("checkbutton");
                Tiletemplate scriptcall = (Tiletemplate)child;
                scriptcall.buttonpressed();
                if (button.ButtonPressed)
                {
                    button.ButtonPressed = false;
                }
                else
                {
                    button.ButtonPressed = true;
                }
            }
            else { continue; }

        }
        //private void ApplySVG(ImageTexture texture)
        //{
        //    TextureRect tileSVG = GetNode<TextureRect>("tilesvg");
        //    tileSVG.Texture = texture;
        //}
    }


    private void CheckForPreviousTiles(Panel Tile)
    {
        string projectPath = @$"{ProjectsDir}{tileCache.ActiveProjectName}/project.json";
        GD.Print("Generated Project Path" + projectPath);
        var rawJSON = File.ReadAllText(projectPath);

        ProjectJSONProperties importProjectJSON = JsonSerializer.Deserialize<ProjectJSONProperties>(rawJSON);

        if (importProjectJSON.FirstLaunch)
        {
            return;
        }

        //var InitializedTiles = GlobalTabSelected.GetChildren(); 

        var childName = Tile.Name;
        GD.Print($"INSTANCED TILE NAME: {childName}");
        if (importProjectJSON.LastSelectedTiles.Contains(childName))
        {
            GD.Print($"Found Previous Tile: {childName}");
            CheckButton childButton = Tile.GetNode<CheckButton>("checkbutton");
            childButton.ButtonPressed = true;
            Tiletemplate scriptAccess = (Tiletemplate)Tile;
            GD.Print($"Tile Template as TileTemplate: {scriptAccess} ");
            scriptAccess.buttonpressed();
        }

        
    }
}