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
            // Screen Properties (xresolution, width, etc)
            TreeItem width = extensionRoot.CreateChild();
                width.SetText(0, "Screen Width");
                width.SetText(1, AttachedScreen.Width.ToString());
                width.SetEditable(1, true);

            TreeItem height = extensionRoot.CreateChild();
                height.SetText(0, "Screen Height");
                height.SetText(1, AttachedScreen.Height.ToString());
                height.SetEditable(1, true);

            TreeItem xResolution = extensionRoot.CreateChild();
                height.SetText(0, "X Resolution");
                height.SetText(1, AttachedScreen.ResolutionX.ToString());
                height.SetEditable(1, true);

            TreeItem yResolution = extensionRoot.CreateChild();
                height.SetText(0, "Y Resolution");
                height.SetText(1, AttachedScreen.ResolutionY.ToString());
                height.SetEditable(1, true);

        }
        private enum PropertyChildren
        {
            Width,
            Height,
            ResolutionX,
            ResolutionY
        }

        public void HandleItemEdited(TreeItem editedItem) 
        {
            int index = editedItem.GetIndex();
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
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
