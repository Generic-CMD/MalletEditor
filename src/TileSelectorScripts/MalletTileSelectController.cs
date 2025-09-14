using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using Mallet.src.Static;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
public partial class MalletTileSelectController : Control
{
    public enum SelectorTabs
    {
        Sawyer,
        Arid,
        Donkk,
        Arctic,
        Volcanic,
        Misc
    }

    public PackedScene TileObject;
    private string Continent = "mega_island";
    public TabContainer TabContainer;
    private int MaxYPosition;
    private int MaxXPosition;
    ColorRect MouseDragArea;
    Rect2 Rect2DragArea;
    Vector2 MousePositionOnSelection;
    public override void _Ready()
    {
        TileObject = GD.Load<PackedScene>("tiletemplate.tscn");
        TabContainer = GetNode<TabContainer>("PanelContainer/TabContainer");
        TabContainer.TabChanged += SelectorTabChanged;
        var _ = LoadTileGrid();
    }

    private void SelectorTabChanged(long tab)
    {
        switch ((SelectorTabs)tab)
        {
            case SelectorTabs.Sawyer:
                Continent = "mega_island";
                break;
            case SelectorTabs.Arid:
                Continent = "arid_island";
                break;
            case SelectorTabs.Donkk:
                Continent = "island_33_tile";
                break;
            case SelectorTabs.Volcanic:
                Continent = "volcanic";
                break;
            case SelectorTabs.Arctic:
                Continent = "arctic";
                break;
            case SelectorTabs.Misc:
                Continent = "Misc";
                break;
            default:
                return;
        }

        var _  = LoadTileGrid();
    }

    public override void _Input(InputEvent @event)
    {
        #region Drag to Select Handling (I regioned this so its easy to find)
        if (@event is InputEventMouseButton mouseEvent)
        {
            if (Input.IsActionJustPressed("mouse_left"))
            {
                MousePositionOnSelection = GetViewport().GetMousePosition();
                MouseDragArea = new ColorRect()
                {
                    Color = new Color(0.1f, 0.45f, 0.8f, 0.35f)
                };
                AddChild(MouseDragArea);
            }
            if (Input.IsActionJustReleased("mouse_left"))
            {
                var MousePosition = GetViewport().GetMousePosition();
                Rect2DragArea = MouseDragArea.GetGlobalRect();
                GD.Print($"Release is running with a rect 2 of {Rect2DragArea}");
                MouseDragArea.QueueFree();
                var Threshold = new Vector2(10, 10);
                var MouseDelta = MousePosition - MousePositionOnSelection;
                GD.Print(MouseDelta);
                if (MouseDelta.Abs() >= Threshold)
                {
                    CheckDragSelectionRect(Rect2DragArea);
                }
            }
        }

        if (Input.IsMouseButtonPressed(Godot.MouseButton.Left))
        {
            Vector2 activePos = GetViewport().GetMousePosition();
            float x = MathF.Min(activePos.X, MousePositionOnSelection.X);
            float y = MathF.Min(activePos.Y, MousePositionOnSelection.Y);
            MouseDragArea.Position = new Vector2(x, y);
            MouseDragArea.Size = new Vector2(MathF.Abs(activePos.X - MousePositionOnSelection.X), MathF.Abs(activePos.Y - MousePositionOnSelection.Y));
        }

        #endregion
    }

    private async Task LoadTileGrid()
    {
        MaxYPosition = 0;
        MaxXPosition = 0;
        var TabControl = TabContainer.GetCurrentTabControl();
        var TabGrid = TabControl?.GetNodeOrNull<HFlowContainer>("Grid");
        if (TabGrid != null) return;

        var TGrid = new HFlowContainer()
        {
            Name = "Grid"
        };

        TabControl.AddChild(TGrid);
        string PathToTiles = $"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles/";
        Dictionary<Node,string> BinsToLoad = new Dictionary<Node,string>();
        foreach (var file in Directory.GetFiles(PathToTiles))
        {
            var FileName = Path.GetFileNameWithoutExtension(file);
            if (file.Contains("map_geometry") || file.Contains("instances")) continue;
            // gonna introduce some special handing here for "misc" tiles, because its the easiest way to do it in this system
            if (!file.Contains(Continent) && Continent != "Misc") continue;
            else if (Continent == "Misc")
            {
                if (StormworksTilesPositions.TileIsPresentInMajorLandmass(FileName))
                {
                    continue;
                }
            }
            
            var TileObjectInstance = TileObject.Instantiate();
            TileObjectInstance.GetNode<Label>("tilename").Text = FileName.Replace(Continent + '_', string.Empty);
            TileObjectInstance.Name = FileName;
           
            //HACK: THIS IS BAD!
            //TODO: MAKE THIS HANDLE MOD PROJECT FILE PATH TOO

            if (File.Exists(file.GetBaseName() + "_map_geometry" + ".bin"))
            {
                BinsToLoad.Add(TileObjectInstance, file.GetBaseName() + "_map_geometry" + ".bin");
            }
            TGrid.AddChild(TileObjectInstance);

            int ContinentXSize;
            if (Continent != "Misc")
            {
                //Annoying special handing I have to do, because arid island starts at 2 instead of 0 for some reason..?
                ContinentXSize = Continent == "arid_island" ? DetermineGridXColumnCount(FileName) - 3 : DetermineGridXColumnCount(FileName);
                ContinentXSize *= 57; // im multiplying by 57 here since the width of an individual instanced "tile instance" scene is 57 when including spacing
            }
            else
            {
                ContinentXSize = 850;
            }


                TGrid.CustomMinimumSize = new Vector2(ContinentXSize, 0);
        }
        FillGapsInContainer(TGrid);
        SortChildrenOfGrid(TGrid);

        await Task.Run(() =>
        {
            Parallel.ForEach(BinsToLoad , LoadMapBin);
        });

    }

    private void LoadMapBin(KeyValuePair<Node, string> QueuedBins)
    {
        ImageTexture AppliedImageTexture;
        var BinFileName = Path.GetFileNameWithoutExtension(QueuedBins.Value);
        var ConditionalWebPFile = $"{BinFileName}.webp";
        var BinCacheDirectory = ProjectSettings.GlobalizePath("user://MapBinCache");
        string CachedBinsDirectory;
        if (Path.Exists(BinCacheDirectory))
        {
            CachedBinsDirectory = BinCacheDirectory;
        }
        else
        {
            throw new FileNotFoundException(nameof(CachedBinsDirectory));
        }
        var PotentialModBinPath = ProjectResourceResolver.FilePathExistsInMod(QueuedBins.Value);
        var ConditionalCachedWebPFilePath = $"{CachedBinsDirectory}/{ConditionalWebPFile}";
        if (!(QueuedBins.Value == PotentialModBinPath))
        {
            AppliedImageTexture = StormworksMapBinConverter.FromFile(PotentialModBinPath);
            GD.Print("Modded Map Bin Found. Sourcing " + PotentialModBinPath);
        }
        else if (File.Exists(ConditionalCachedWebPFilePath))
        {
            var CachedImage = new Image();
            CachedImage.Load(ConditionalCachedWebPFilePath);
            AppliedImageTexture = ImageTexture.CreateFromImage(CachedImage);
            GD.Print("Using Cached Image");
        }
        else
        {
            GD.Print("Generating MapBin");
            AppliedImageTexture = StormworksMapBinConverter.FromFile(QueuedBins.Value);
            var ImageToBeCached = AppliedImageTexture.GetImage();
            ImageToBeCached.SaveWebp(ConditionalCachedWebPFilePath);

        }
        AppliedImageTexture.SetSizeOverride(new Vector2I(67, 67));
        CallDeferred("AddTextureToTile", QueuedBins.Key, AppliedImageTexture);

    }
    private void AddTextureToTile(Node Node, ImageTexture texture)
    {
        Node.GetNode<TextureRect>("tilesvg").Texture = texture;
    }
    public static string CheckStoredTilePositions(string File)
    {   
        var DonkkTiles = StormworksTilesPositions.DonkkTilePositions;
        var ArcticTiles = StormworksTilesPositions.ArcticTilePositions;
        if (StormworksTilesPositions.DonkkTilePositions.ContainsKey(File))
        {
            return $"Donkk_{DonkkTiles[File].X}_{DonkkTiles[File].Y}";
        }
        else if (StormworksTilesPositions.ArcticTilePositions.ContainsKey(File))
        {
            return $"Arctic_{ArcticTiles[File].X}_{ArcticTiles[File].Y}";
        }
        else
        {
            return File;
        }
    }
    public bool CheckForFormatBypass(float x, float y)
    {
        //HACK: for loop & table w/ Vector3s...
        if (x == 9 && y == 1)
        {
            return true;
        }
        else if (x == 10 && y == 1)
        {
            return true;
        }
        else if (x == 10 && y == 2)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public void FillGapsInContainer(Control Grid)
    {
        if (Continent == "Misc") return;

        var CurrentTiles = Grid.GetChildren();

        var minX = CurrentTiles.Min(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name).X);
        var maxX = CurrentTiles.Max(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name).X);
        var minY = CurrentTiles.Min(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name).Y);
        var maxY = CurrentTiles.Max(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name).Y);

        for (float y = maxY; y >= minY; y--)
        {
            for (float x = minX; x <= maxX; x++)
            {
                //stupidly long conditional statement that has to exist because the devs decided to have inconsistent naming conventions
                if (Grid.GetNodeOrNull($"{Continent}_{x}_{y}") == null && Grid.GetNodeOrNull($"{Continent}_{y}{x+1}") == null && Grid.GetNodeOrNull($"{Continent}_{y}{x}") == null && Grid.GetNodeOrNull($"{Continent}_tile_{y}{x}") == null && Grid.GetNodeOrNull($"{Continent}_tile_{y}{x+1}") == null)
                {
                    if (Continent == "arctic" && StormworksTilesPositions.ArcticTilePositions.ContainsValue(new Vector2(x, y))) continue;
                    else
                    {
                        if (CheckForFormatBypass(x, y))
                        {
                            continue;
                        }
                    }

                    //HACK: Specific bypasses that ill fix later


                    var EmptyTile = new Panel()
                    {
                        Size = new Vector2(49, 49),
                        CustomMinimumSize = new Vector2(49, 49),
                        Name = $"{Continent}_{x}_{y}_empty"
                    };
                    Grid.AddChild(EmptyTile);
                }
            }
        }

    }
    public void SortChildrenOfGrid(Control Grid)
    {
        var Children = Grid.GetChildren();

        List<Node> SortedChildren;
        if (Continent == "arctic" || Continent == "island_33_tile")
        {
            SortedChildren = Children
            .OrderBy(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name).Y)
            .ThenBy(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name).X)
            .ToList();
        }
        else
        {
            SortedChildren = Children
            .OrderByDescending(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name).Y)
            .ThenBy(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name).X)
            .ToList();
        }

        for (int i = 0; i < SortedChildren.Count; i++)
        {
            Grid.MoveChild(SortedChildren[i], i);
            //GD.Print("Sorting Child " + SortedChildren[i].Name + "to slot " + i);
        }

    }
    public int DetermineGridYColumnCount(string FileName)
    {
        Vector2 RelativeTilePosition = StormworksTilesPositions.DeriveRelativeTilePosition(FileName);
        if (RelativeTilePosition.Y > MaxYPosition)
        {
            MaxYPosition = (int)RelativeTilePosition.Y;
        }
        return MaxYPosition;
    }   
    public int DetermineGridXColumnCount(string FileName)
    {
        Vector2 RelativeTilePosition = StormworksTilesPositions.DeriveRelativeTilePosition(FileName);
        if (RelativeTilePosition.X > MaxXPosition)
        {
            MaxXPosition = (int)RelativeTilePosition.X;
        }
        return MaxXPosition;
    }


    private void CheckDragSelectionRect(Rect2 selectionRect)
    {
        var TabControl = TabContainer.GetCurrentTabControl().GetNode("Grid");
        var children = TabControl.GetChildren();
        foreach (Node child in children)
        {
            string Name = child.Name;
            if (Name.Contains("empty")) continue;
            var PanelChild = (Panel)child;
            Rect2 childRect = PanelChild.GetGlobalRect();
            if (selectionRect.Intersects(childRect))
            {
                Button button = child.GetNode<Button>("checkbutton");
                MalletSelectorTileObject InstancedTile = (MalletSelectorTileObject)child;
                InstancedTile.buttonpressed();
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
    }
}
