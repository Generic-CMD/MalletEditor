using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	//TODO: PRESETS FOR SIZE
	public class EditAreaPropertyExtension : IPropertyMenuExtension
    {
        private enum TreeTypes
        {
            id,
            parentid,
            gridsize,
            isstatic,
            isinvis
        }
        private StormworksEditArea AttachedEditArea;
        public EditAreaPropertyExtension(StormworksEditArea editArea) 
        {
            AttachedEditArea = editArea;
        }
        public void GetPropertyExtension(TreeItem extensionRoot)
        {
            extensionRoot.SetText(0, "Edit Area");

            TreeItem TreeIdentifier = extensionRoot.CreateChild();
            TreeIdentifier.SetText(0, "ID");
            TreeIdentifier.SetText(1, AttachedEditArea.Name);
            TreeIdentifier.SetEditable(1, true);

            TreeItem TreePID = extensionRoot.CreateChild();
            TreePID.SetText(0, "Parent ID");
            TreePID.SetText(1, AttachedEditArea.ParentId);
            TreePID.SetEditable(1, true);
            #region Scale Specific Tree
            TreeItem TreeScaleParent = extensionRoot.CreateChild();
            TreeScaleParent.SetText(0, "Edit Area Size");
            TreeItem ScaleX = TreeScaleParent.CreateChild();
            ScaleX.SetText(1, AttachedEditArea.Scale.X.ToString());
            ScaleX.SetText(0, "X");
            ScaleX.SetEditable(1, true);

            TreeItem ScaleY = TreeScaleParent.CreateChild();
            ScaleY.SetText(1, AttachedEditArea.Scale.Y.ToString());
            ScaleY.SetText(0, "Y");
            ScaleY.SetEditable(1, true);

            TreeItem ScaleZ = TreeScaleParent.CreateChild();
            ScaleZ.SetText(1, AttachedEditArea.Scale.Z.ToString());
            ScaleZ.SetText(0, "Z");
            ScaleZ.SetEditable(1, true);
            #endregion

            TreeItem TreeGrid = extensionRoot.CreateChild();
            TreeGrid.SetText(0, "Grid Size");
            TreeGrid.SetText(1, AttachedEditArea.GridSize.ToString());
            TreeGrid.SetEditable(1, true);

            TreeItem TreeStatic = extensionRoot.CreateChild();
            TreeStatic.SetText(0, "Is Static");
            TreeStatic.SetCellMode(1, TreeItem.TreeCellMode.Check);
            TreeStatic.SetChecked(1, AttachedEditArea.IsStatic);
            TreeStatic.SetEditable(1, true);

            TreeItem TreeInvis = extensionRoot.CreateChild();
            TreeInvis.SetText(0, "Is Invisible Vehicle");
            TreeInvis.SetCellMode(1, TreeItem.TreeCellMode.Check);
            TreeInvis.SetChecked(1, AttachedEditArea.IsInvisibleVehicle);
            TreeInvis.SetEditable(1, true);
        }
        public void HandleItemEdited(object extensionItemObject, EventArgs _)
        {
            var TreeItem = extensionItemObject as TreeItem;
            var editedText = TreeItem.GetText(1);
            var editedBool = TreeItem.IsChecked(1);
            var TreeIndex = TreeItem.GetIndex();
            GD.Print(TreeItem.GetText(0));
            if (TreeItem.GetParent().GetText(0) != "Edit Area Size") // special handling since i have a tree in a tree
            {
                switch (TreeIndex)
                {
                    case (int)TreeTypes.id:
                        AttachedEditArea.Name = editedText; break;
                    case (int)TreeTypes.parentid:
                        AttachedEditArea.ParentId = editedText; break;
                    case (int)TreeTypes.gridsize:
                        AttachedEditArea.GridSize = int.Parse(editedText); break;
                    case (int)TreeTypes.isstatic:
                        AttachedEditArea.IsStatic = editedBool; break;
                    case (int)TreeTypes.isinvis:
                        AttachedEditArea.IsInvisibleVehicle = editedBool; break;
                }
            }
            else
            {
                switch (TreeIndex) // 0 us x, 1 is y, 2 is z, little bit of magic numbers here but i really cant care to add another enum - working with these trees is = annoying.. 
                {
                    case 0:
                        AttachedEditArea.Scale = new Vector3(float.Parse(editedText), AttachedEditArea.Scale.Y, AttachedEditArea.Scale.Z);
                        break;
                    case 1:
                        AttachedEditArea.Scale = new Vector3(AttachedEditArea.Scale.X, float.Parse(editedText), AttachedEditArea.Scale.Z);
                        break;
                    case 2:
                        AttachedEditArea.Scale = new Vector3(AttachedEditArea.Scale.X, AttachedEditArea.Scale.Y, float.Parse(editedText));
                        break;
                }
            }
        }
        public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
    }
}
