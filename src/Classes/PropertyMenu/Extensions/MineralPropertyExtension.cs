using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using System;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class MineralPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksMineral AttachedMineral;
		public MineralPropertyExtension(StormworksMineral attachedMineral)
		{
			AttachedMineral = attachedMineral;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Mineral");

			TreeItem identifier = extensionRoot.CreateChild();
				identifier.SetText(0, "ID");
				identifier.SetText(1, AttachedMineral.Name);
				identifier.SetEditable(1, true);
			
			TreeItem parent = extensionRoot.CreateChild();
				parent.SetText(0, "Parent ID");
				parent.SetText(1, AttachedMineral.ParentId);
				parent.SetEditable(1, true);

			TreeItem properties = extensionRoot.CreateChild();
				properties.SetText(0, "Properties");

			TreeItem oreType = properties.CreateChild();
				oreType.SetText(0, "Ore Type");
				oreType.SetCellMode(1, TreeItem.TreeCellMode.Range);
				oreType.SetText(1, $"Coal,Iron,Aluminum,Gold,GoldRichDirt,Uranium");
				oreType.SetEditable(1, true);
				oreType.SetRange(1, AttachedMineral.OreType);

		}

		private enum ExtensionRootChildren
		{
			ID,
			ParentID
		}
		private enum PropertyChildren
		{
			OreType
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();
			if (parentText == "Mineral")
			{
				switch ((ExtensionRootChildren)index)
				{
					case ExtensionRootChildren.ID:
						AttachedMineral.Name = editedItem.GetText(1);//HACK: technically if there is already another object with the name, it would set the name in the godot tree to whatever the id is WITH a number. The issue is the tree item's text wont actually update. This is maybe resolved by double setting that tree item like i have here?
						editedItem.SetText(1, AttachedMineral.Name);
						break;
					case ExtensionRootChildren.ParentID:
						AttachedMineral.ParentId = editedItem.GetText(1); //Issue stated above is not a thing here, since a object can be a parent to multiple objects.
						break;
				}
			}
			else
			{
				switch ((PropertyChildren)index)
				{
					case PropertyChildren.OreType:
						
						AttachedMineral.OreType = (int) System.Enum.Parse<OreTypes>(editedItem.GetText(1));
						break;
				}
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
