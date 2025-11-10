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
	public class FirePropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksFire AttachedFire;
		public FirePropertyExtension(StormworksFire attachedFire)
		{
			AttachedFire = attachedFire;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Fire");

			TreeItem fireIdentifier = extensionRoot.CreateChild();
				fireIdentifier.SetText(0, "ID");
				fireIdentifier.SetText(1, AttachedFire.Name);
				fireIdentifier.SetEditable(1, true);
			
			TreeItem fireParent = extensionRoot.CreateChild();
				fireParent.SetText(0, "Parent ID");
				fireParent.SetText(1, AttachedFire.ParentId);
				fireParent.SetEditable(1, true);

			TreeItem fireProperties = extensionRoot.CreateChild();
				fireProperties.SetText(0, "Properties");

			TreeItem magnitude = fireProperties.CreateChild();
				magnitude.SetText(0, "Magnitude");
				magnitude.SetText(1, AttachedFire.Magnitude.ToString());
				magnitude.SetEditable(1, true);

			TreeItem size = fireProperties.CreateChild();
				size.SetText(0, "Size");
				size.SetText(1, AttachedFire.Size.ToString());
				size.SetEditable(1, true);
		}

		private enum ExtensionRootChildren
		{
			ID,
			ParentID
		}
		private enum PropertyChildren
		{
			Magnitude,
			Size,
		}
		public void HandleItemEdited(object extensionItemObject, EventArgs _)
		{
			var editedItem = extensionItemObject as TreeItem;
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();
			if (parentText == "Fire")
			{
				switch ((ExtensionRootChildren)index)
				{
					case ExtensionRootChildren.ID:
						AttachedFire.Name = editedItem.GetText(1);//HACK: technically if there is already another object with the name, it would set the name in the godot tree to whatever the id is WITH a number. The issue is the tree item's text wont actually update. This is maybe resolved by double setting that tree item like i have here?
						editedItem.SetText(1, AttachedFire.Name);
						break;
					case ExtensionRootChildren.ParentID:
						AttachedFire.ParentId = editedItem.GetText(1); //Issue stated above is not a thing here, since a object can be a parent to multiple objects.
						break;
				}
			}
			else
			{
				switch ((PropertyChildren)index)
				{
					case PropertyChildren.Magnitude:
						AttachedFire.Magnitude = editedItem.GetText(1).ToFloat();
						break;
					case PropertyChildren.Size:
						AttachedFire.Size = editedItem.GetText(1).ToFloat();
						break;
				}
			}
		}

		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
