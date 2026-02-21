using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

			TreeItem identifier = extensionRoot.CreateChild();
				identifier.SetText(0, "ID");
				identifier.SetText(1, AttachedObject.Name);
				identifier.SetEditable(1, true);
			
			TreeItem parent = extensionRoot.CreateChild();
				parent.SetText(0, "Parent ID");
				parent.SetText(1, AttachedObject.ParentId);
				parent.SetEditable(1, true);

			TreeItem properties = extensionRoot.CreateChild();
				properties.SetText(0, "Properties");

			TreeItem magnitude = properties.CreateChild();
				magnitude.SetText(0, "ItemType");
				magnitude.SetCellMode(1, TreeItem.TreeCellMode.Range);
				magnitude.SetText(1, "Crate,Ball,Television,Chair,FoodTrolley,MedTrolley,OfficeChair,Book,Bottle,FryingPan,Mug,Saucepan,OfficeStool,Telescope,Log,BinTrashcan,Book2,BlueBarrel,BuoyancyRing,Container,GasCanister,Pallet,StorageBin,Extinguisher,ToolTrolley,Cafetiere,ToolsDrawer,GlassCup,Microwave,Plate,ClosedBox,OpenBox,DeskLamp,EraserBoard,Folder,Funnel,Lamp,Microscope,Notebook,MarkerPen,Pencil,Scales,ScienceBeaker,ScienceGraduatedCylinder,ScienceFlask,Tub1,Tub2,FileStack,ToxicBarrel");
				magnitude.SetEditable(1, true);
				magnitude.SetRange(1, AttachedObject.ItemTypeTranslation.IndexOf(AttachedObject.ItemType) );

		}

		private enum ExtensionRootChildren
		{
			ID,
			ParentID
		}
		private enum PropertyChildren
		{
			ItemType
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();
			if (parentText == "Dynamic Marker")
			{
				switch ((ExtensionRootChildren)index)
				{
					case ExtensionRootChildren.ID:
						AttachedObject.Name = editedItem.GetText(1);//HACK: technically if there is already another object with the name, it would set the name in the godot tree to whatever the id is WITH a number. The issue is the tree item's text wont actually update. This is maybe resolved by double setting that tree item like i have here?
						editedItem.SetText(1, AttachedObject.Name);
						break;
					case ExtensionRootChildren.ParentID:
						AttachedObject.ParentId = editedItem.GetText(1); //Issue stated above is not a thing here, since a object can be a parent to multiple objects.
						break;
				}
			}
			else
			{
				switch ((PropertyChildren)index)
				{
					case PropertyChildren.ItemType:
						int selectedIndex = (int)editedItem.GetRange(1);
						AttachedObject.ItemType = AttachedObject.ItemTypeTranslation[selectedIndex];
						AttachedObject.SetMarkerMesh();
						break;
				}
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
