using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Enum;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
    public enum MarkerType
    {
        FastTravel1 = 1,
        FastTravel2 = 2,
        FastTravel3 = 3,
        FastTravel4 = 4,
        FastTravel5 = 5,
        VistaFrom = 6,
        VistaTo = 7,
        Position = 8,
        Loot = 9,
        Unknown10 = 10,
        Unknown11 = 11,
        Npc = 12,
        VehicleSpawn = 13,
        MapLabel = 14,
        FuelPurchase = 15,
        Unknown16 = 16,
        Unknown17 = 17,
        Unknown18 = 18
    }

    public enum LootType
    {
        CrateFloating = 0,
        ChestSinking = 1
    }

    public enum FuelType
    {
        Diesel = 0,
        JetFuel = 2,
        CrudeOil = 5
    }

    public enum MarkerIconType
    {
        None = 0,
        Cross = 1,
        Wreckage = 2,
        Terminal = 3,
        Military = 4,
        Heritage = 5,
        OilRig = 6,
        Industrial = 7,
        Hospital = 8,
        Science = 9,
        Airport = 10,
        Coastguard = 11,
        Lighthouse = 12,
        Unknown13 = 13,
        Unknown14 = 14,
        Unknown15 = 15,
        HospitalShip = 16,
        RefuelerPlane = 17,
        Ore = 18,
        Ingot = 19,
        Fish = 20,
        Dollar = 21
    }

    public partial class StormworksTileMarker :
        GenericStormworksObject,
        IStormworksLike,
        IStormworksLoadable<StormworksTileMarker>,
        ISelectable
    {
        #region IStormworksLike Properties Implementation
        public string ElementType { get; } = "tile_markers";
        public string ParentId { get; set; }
        public string Id { get; set; }
        public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
        public bool DefaultTransformSerialization { get; } = true;
        public StormworksLoadable LoadableContainer { get; set; }
        public bool IsInAsset { get; set; }
        public string AssetName { get; set; }
        #endregion

        #region ISelectable Properties Implementation
        public bool IsSelectable { get; set; } = true;
        public event EventHandler LocalTransformChanged;
        public override void _Notification(int what)
        {
            if (what == NotificationLocalTransformChanged)
                LocalTransformChanged?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        private StormworksTileMarker()
        {
            AddToGroup(ElementType);
        }

        public MarkerType MarkerType { get; set; }
        public string StringData { get; set; }
        public MarkerIconType Icon { get; set; }
        public bool FluidIsSell { get; set; }
        public FuelType FluidType { get; set; }
        public bool IsInOcean { get; set; }

        public XElement SerializeToXML()
        {
            var element = new XElement("markers");
            element.Add(
                new XAttribute("marker_type", (int)MarkerType),
                StringData != null ? new XAttribute("string_data", StringData) : null,
                Icon != MarkerIconType.None ? new XAttribute("icon", (int)Icon) : null,
                FluidIsSell != false ? new XAttribute("fluid_is_sell", FluidIsSell) : null,
                (int)FluidType != 0 ? new XAttribute("fluid_type", (int)FluidType) : null,
                IsInOcean != false ? new XAttribute("is_in_ocean", IsInOcean) : null
            );
            return element;
        }

        public static StormworksTileMarker LoadFromXML(XElement xml)
        {
            var newElement = new StormworksTileMarker()
            {
                Id = xml.Attribute("id").Value,
                ParentId = xml.Attribute("parent_id")?.Value ?? null,
                MarkerType = (MarkerType)int.Parse(xml.Attribute("marker_type")?.Value ?? "1"),
                StringData = xml.Attribute("string_data")?.Value,
                Icon = (MarkerIconType)int.Parse(xml.Attribute("icon")?.Value ?? "0"),
                FluidIsSell = bool.Parse(xml.Attribute("fluid_is_sell")?.Value ?? "false"),
                FluidType = (FuelType)int.Parse(xml.Attribute("fluid_type")?.Value ?? "0"),
                IsInOcean = bool.Parse(xml.Attribute("is_in_ocean")?.Value ?? "false"),
            };
            newElement.Mesh = CreateObjectRepresentitive(new Vector3(2f,2f,2f), "res://src/EditorMaterials/TileMarkerMaterial.tres");
            newElement.PositionObject(xml.Element("transform"));
            return newElement;
        }

        public PropertyExtensionGroup GetMenuExtension()
        {
            return new PropertyExtensionGroup(
                new TileMarkerPropertyExtension(this)
            );
        }
    }
}
