using System;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
    public class TileMarkerPropertyExtension : IPropertyMenuExtension
	{
        private readonly StormworksTileMarker AttachedElement;

        private const string MarkerTypeOptions =
            "FastTravel1,FastTravel2,FastTravel3,FastTravel4,FastTravel5," +
            "VistaFrom,VistaTo,Position,Loot,Unknown10,Unknown11," +
            "Npc,VehicleSpawn,MapLabel,FuelPurchase,Unknown16,Unknown17,Unknown18";

        private const string FuelTypeOptions = "Diesel,JetFuel,CrudeOil";

        private const string IconTypeOptions =
            "None,Cross,Wreckage,Terminal,Military,Heritage,OilRig,Industrial," +
            "Hospital,Science,Airport,Coastguard,Lighthouse,Unknown13,Unknown14," +
            "Unknown15,HospitalShip,RefuelerPlane,Ore,Ingot,Fish,Dollar";

        public TileMarkerPropertyExtension(StormworksTileMarker attachedElement)
        {
            AttachedElement = attachedElement;
        }

        public void GetPropertyExtension(TreeItem extensionRoot)
        {
            extensionRoot.SetText(0, "Tile Marker");

            // MarkerType: values 1-18, index offset of 1
            TreeItem markerType = extensionRoot.CreateChild();
            markerType.SetText(0, "Marker Type");
            markerType.SetCellMode(1, TreeItem.TreeCellMode.Range);
            markerType.SetText(1, MarkerTypeOptions);
            markerType.SetRangeConfig(1, 0, 17, 1);
            markerType.SetRange(1, (int)AttachedElement.MarkerType - 1);
            markerType.SetEditable(1, true);

            TreeItem stringData = extensionRoot.CreateChild();
            stringData.SetText(0, "String Data");
            stringData.SetText(1, AttachedElement.StringData ?? "");
            stringData.SetEditable(1, true);

            TreeItem icon = extensionRoot.CreateChild();
            icon.SetText(0, "Icon");
            icon.SetCellMode(1, TreeItem.TreeCellMode.Range);
            icon.SetText(1, IconTypeOptions);
            icon.SetRangeConfig(1, 0, 21, 1);
            icon.SetRange(1, (int)AttachedElement.Icon);
            icon.SetEditable(1, true);

            TreeItem fluidIsSell = extensionRoot.CreateChild();
            fluidIsSell.SetText(0, "Fluid Is Sell");
            fluidIsSell.SetCellMode(1, TreeItem.TreeCellMode.Check);
            fluidIsSell.SetChecked(1, AttachedElement.FluidIsSell);
            fluidIsSell.SetEditable(1, true);

            // FuelType: map Diesel=0, JetFuel=2, CrudeOil=5 to indices 0,1,2
            TreeItem fluidType = extensionRoot.CreateChild();
            fluidType.SetText(0, "Fluid Type");
            fluidType.SetCellMode(1, TreeItem.TreeCellMode.Range);
            fluidType.SetText(1, FuelTypeOptions);
            fluidType.SetRangeConfig(1, 0, 2, 1);
            fluidType.SetRange(1, FuelTypeToIndex(AttachedElement.FluidType));
            fluidType.SetEditable(1, true);

            TreeItem isInOcean = extensionRoot.CreateChild();
            isInOcean.SetText(0, "Is In Ocean");
            isInOcean.SetCellMode(1, TreeItem.TreeCellMode.Check);
            isInOcean.SetChecked(1, AttachedElement.IsInOcean);
            isInOcean.SetEditable(1, true);
        }
        private enum PropertyChildren
        {
            MarkerType,
            StringData,
            Icon,
            FluidIsSell,
            FluidType,
            IsInOcean
        }

        // FuelType has non-contiguous int values so we map to/from index manually
        private static int FuelTypeToIndex(FuelType type) => type switch
        {
            FuelType.Diesel => 0,
            FuelType.JetFuel => 1,
            FuelType.CrudeOil => 2,
            _ => 0
        };

        private static FuelType IndexToFuelType(int index) => index switch
        {
            0 => FuelType.Diesel,
            1 => FuelType.JetFuel,
            2 => FuelType.CrudeOil,
            _ => FuelType.Diesel
        };

        public void HandleItemEdited(TreeItem editedItem)
        {
            int index = editedItem.GetIndex();
            switch ((PropertyChildren)index)
            {
                case PropertyChildren.MarkerType:
                    // range index 0-17 maps to MarkerType 1-18
                    AttachedElement.MarkerType = (MarkerType)((int)editedItem.GetRange(1) + 1);
                    break;
                case PropertyChildren.StringData:
                    AttachedElement.StringData = editedItem.GetText(1);
                    break;
                case PropertyChildren.Icon:
                    AttachedElement.Icon = (MarkerIconType)(int)editedItem.GetRange(1);
                    break;
                case PropertyChildren.FluidIsSell:
                    AttachedElement.FluidIsSell = editedItem.IsChecked(1);
                    break;
                case PropertyChildren.FluidType:
                    AttachedElement.FluidType = IndexToFuelType((int)editedItem.GetRange(1));
                    break;
                case PropertyChildren.IsInOcean:
                    AttachedElement.IsInOcean = editedItem.IsChecked(1);
                    break;
            }
        }

        public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
    }
}
