using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class DynamicMarkerPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksDynamicMarker AttachedObject;
		public DynamicMarkerPropertyExtension(StormworksDynamicMarker attachedObject)
		{
			AttachedObject = attachedObject;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Dynamic Marker");

			TreeItem magnitude = extensionRoot.CreateChild();
			magnitude.SetText(0, "ItemType");
			magnitude.SetCellMode(1, TreeItem.TreeCellMode.Range);
			//HACK: String of doom
			magnitude.SetText(1, "Crate,Ball,Television,Chair,FoodTrolley,MedTrolley,OfficeChair,Book,Bottle,FryingPan,Mug,Saucepan,OfficeStool,Telescope,Log,BinTrashcan,Book2,BlueBarrel,BuoyancyRing,Container,GasCanister,Pallet,StorageBin,Extinguisher,ToolTrolley,Cafetiere,ToolsDrawer,GlassCup,Microwave,Plate,ClosedBox,OpenBox,DeskLamp,EraserBoard,Folder,Funnel,Lamp,Microscope,Notebook,MarkerPen,Pencil,Scales,ScienceBeaker,ScienceGraduatedCylinder,ScienceFlask,Tub1,Tub2,FileStack,ToxicBarrel");
			magnitude.SetEditable(1, true);
			magnitude.SetRange(1, AttachedObject.ItemTypeTranslation.IndexOf(AttachedObject.ItemType));

		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			int selectedIndex = (int)editedItem.GetRange(1);
			AttachedObject.ItemType = AttachedObject.ItemTypeTranslation[selectedIndex];
			AttachedObject.SetMarkerMesh();
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
