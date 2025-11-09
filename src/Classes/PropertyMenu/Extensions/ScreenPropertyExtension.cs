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
	public class ScreenPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksScreen AttachedScreen;
		public ScreenPropertyExtension(StormworksScreen screen)
		{
			AttachedScreen = screen;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Screen");

			TreeItem identifier = extensionRoot.CreateChild();
			    identifier.SetText(0, "ID");
			    identifier.SetText(1, AttachedScreen.Name);
			    identifier.SetEditable(1, true);

            TreeItem parent = extensionRoot.CreateChild();
                parent.SetText(0, "Parent ID");
                parent.SetText(1, AttachedScreen.ParentId);
                parent.SetEditable(1, true);

            TreeItem screenProperties = extensionRoot.CreateChild();
            screenProperties.SetText(0, "Properties");
            // Screen Properties (xresolution, width, etc)
            TreeItem width = screenProperties.CreateChild();
                width.SetText(0, "Screen Width");
                width.SetText(1, AttachedScreen.Width.ToString());
                width.SetEditable(1, true);

            TreeItem height = screenProperties.CreateChild();
                height.SetText(0, "Screen Height");
                height.SetText(1, AttachedScreen.Height.ToString());
                height.SetEditable(1, true);

            TreeItem xResolution = screenProperties.CreateChild();
                height.SetText(0, "X Resolution");
                height.SetText(1, AttachedScreen.ResolutionX.ToString());
                height.SetEditable(1, true);

            TreeItem yResolution = screenProperties.CreateChild();
                height.SetText(0, "Y Resolution");
                height.SetText(1, AttachedScreen.ResolutionY.ToString());
                height.SetEditable(1, true);

        }

        private enum ExtensionRootChildren
        {
            ID,
            ParentID
        }
        private enum PropertyChildren
        {
            Width,
            Height,
            ResolutionX,
            ResolutionY
        }

        public void HandleItemEdited(object extensionItemObject, EventArgs _) 
        {
            TreeItem editedItem = extensionItemObject as TreeItem;
            var parentText = editedItem.GetParent().GetText(0);
            int index = editedItem.GetIndex();
            if (parentText == "Screen")
            {
                switch ((ExtensionRootChildren)index)
                {
                    case ExtensionRootChildren.ID:
                        AttachedScreen.Name = editedItem.GetText(1);//HACK: technically if there is already another object with the name, it would set the name in the godot tree to whatever the id is WITH a number. The issue is the tree item's text wont actually update. This is maybe resolved by double setting that tree item like i have here?
                        editedItem.SetText(1, AttachedScreen.Name);
                        break;
                    case ExtensionRootChildren.ParentID:
                        AttachedScreen.ParentId = editedItem.GetText(1); //Issue stated above is not a thing here, since a object can be a parent to multiple objects.
                        break;
                }
            }
            else
            {
                switch ((PropertyChildren)index)
                {
                    case PropertyChildren.Width:
                        AttachedScreen.Width = editedItem.GetText(1).ToFloat();
                        break;
                    case PropertyChildren.Height:
                        AttachedScreen.Height = editedItem.GetText(1).ToFloat();
                        break;
                    case PropertyChildren.ResolutionX:
                        AttachedScreen.ResolutionX = editedItem.GetText(1).ToInt(); 
                        editedItem.SetText(1, AttachedScreen.ResolutionX.ToString()); //I  am double setting here since theoretically the user could provide a float, but it will be rounded to a integer, and the tree needs to represent that
                        break;
                    case PropertyChildren.ResolutionY:
                        AttachedScreen.ResolutionY = editedItem.GetText(1).ToInt();
                        editedItem.SetText(1, AttachedScreen.ResolutionY.ToString()); // same as above
                        break;
                }
            }

        }
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
