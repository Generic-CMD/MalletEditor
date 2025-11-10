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
	public class PerchPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksPerch AttachedPerch;
		public PerchPropertyExtension(StormworksPerch perch)
		{
			AttachedPerch = perch;
		}
		public void GetPropertyExtension(TreeItem extensionRoot) 
		{
			extensionRoot.SetText(0, "Perch");
			TreeItem id = extensionRoot.CreateChild();
				id.SetText(0, "ID");
				id.SetText(1, AttachedPerch.Id);
				id.SetEditable(1, true);

			TreeItem parent = extensionRoot.CreateChild();
				id.SetText(0, "Parent ID");
				id.SetText(1, AttachedPerch.ParentId);
				id.SetEditable(1, true);
		}
		private enum ExtensionRootChildren
		{
			ID,
			ParentID
		}
		public void HandleItemEdited(object extensionItemObject, EventArgs _)
		{
			TreeItem editedItem = extensionItemObject as TreeItem;
			int index = editedItem.GetIndex();
			switch ((ExtensionRootChildren)index)
			{
				case ExtensionRootChildren.ID:
					AttachedPerch.Name = editedItem.GetText(1);//HACK: technically if there is already another object with the name, it would set the name in the godot tree to whatever the id is WITH a number. The issue is the tree item's text wont actually update. This is maybe resolved by double setting that tree item like i have here?
					editedItem.SetText(1, AttachedPerch.Name);
					break;
				case ExtensionRootChildren.ParentID:
					AttachedPerch.ParentId = editedItem.GetText(1); //Issue stated above is not a thing here, since a object can be a parent to multiple objects.
					break;
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
