using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Converters;
using Mallet.src.Singletons;
using Mallet.src.Static;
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
        EditorState.TargetContinent = "mega_island";
var _ = LoadTileGrid();
    }

    private void SelectorTabChanged(long tab)
    {
        EditorState.LoadedTiles.Clear();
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
        EditorState.TargetContinent = Continent;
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
            if (Continent != "Misc")
            {
                if (!file.Contains(Continent) && !(Continent == "arctic" && file.Contains("island_42"))) continue;
            }
            else
            {
                if (StormworksTilesPositions.TileIsPresentInMajorLandmass(FileName))
                {
                    continue;
                }
            }
            
            
            var TileObjectInstance = TileObject.Instantiate();
            TileObjectInstance.GetNode<Label>("tilename").Text = FileName.Replace(Continent + '_', string.Empty);
            TileObjectInstance.Name = FileName;

            if (File.Exists(file.GetBaseName() + "_map_geometry" + ".bin"))
            {
                BinsToLoad.Add(TileObjectInstance, file.GetBaseName() + "_map_geometry" + ".bin");
            }
            TGrid.AddChild(TileObjectInstance);
            if (ProjectState.TilesSelectedLastSession.Contains(FileName))
            {
                EnableTargetTile(TileObjectInstance);
                EditorState.LoadedTiles.Add(FileName);
            }
            int ContinentXSize;

            if (Continent != "Misc")
            {
                //Annoying special handing I have to do, because arid island starts at 2 instead of 0 for some reason..?
                ContinentXSize = Continent == "arid_island" ? DetermineGridXColumnCount(FileName) - 3 : Continent == "mega_island" ? DetermineGridXColumnCount(FileName) : DetermineGridXColumnCount(FileName) + 1;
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
        }
        else
        {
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
    public void FillGapsInContainer(Control Grid)
    {
        if (Continent == "Misc") return;

        var CurrentTiles = Grid.GetChildren();

        var Positions = CurrentTiles
            .Select(item => StormworksTilesPositions.DeriveRelativeTilePosition(item.Name))
            .ToList();

        var minX = Positions.Min(p => p.X);
        var maxX = Positions.Max(p => p.X);
        var minY = Positions.Min(p => p.Y);
        var maxY = Positions.Max(p => p.Y);

        for (float y = maxY; y >= minY; y--)
        {
            for (float x = minX; x <= maxX; x++)
            {
                //these have to exist because the devs decided to have inconsistent naming conventions


                if (Continent == "arctic" && StormworksTilesPositions.ArcticTilePositions.ContainsValue(new Vector2(x, y))) continue;
                else if (Continent == "island_33_tile" && StormworksTilesPositions.DonkkTilePositions.ContainsValue(new Vector2(x, y))) continue;
                else if ((Continent == "mega_island" || Continent == "arid_island" || Continent == "volcanic") && Grid.GetNodeOrNull($"{Continent}_{x}_{y}") != null) continue;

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
                EnableTargetTile(child);
            }
            else { continue; }

        }
    }
    private void EnableTargetTile(Node TileObject)
    {
        Button button = TileObject.GetNode<Button>("checkbutton");
        MalletSelectorTileObject InstancedTile = (MalletSelectorTileObject)TileObject;
        InstancedTile.buttonpressed();
        button.ButtonPressed = !button.ButtonPressed;
    }
}
