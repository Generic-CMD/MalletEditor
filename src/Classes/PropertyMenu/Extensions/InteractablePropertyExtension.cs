using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
    public class InteractablePropertyExtension : IPropertyMenuExtension
    {
        private readonly StormworksInteractable AttachedInteractable;
        public InteractablePropertyExtension(StormworksInteractable interactable)
        {
            AttachedInteractable = interactable;
        }
        public void GetPropertyExtension(TreeItem extensionRoot)
        {
            extensionRoot.SetText(0, "Interactable");

            TreeItem TreeIdentifier = extensionRoot.CreateChild();
            TreeIdentifier.SetText(0, "ID");
            TreeIdentifier.SetText(1, AttachedInteractable.Name);
            TreeIdentifier.SetEditable(1, true);

            TreeItem TreePID = extensionRoot.CreateChild();
            TreePID.SetText(0, "Parent ID");
            TreePID.SetText(1, AttachedInteractable.ParentID);
            TreePID.SetEditable(1, true);

            #region Scale Specific Tree
            TreeItem TreeScaleParent = extensionRoot.CreateChild();
            TreeScaleParent.SetText(0, "Interactable Size");
            TreeItem ScaleX = TreeScaleParent.CreateChild();
            ScaleX.SetText(1, AttachedInteractable.Scale.X.ToString());
            ScaleX.SetText(0, "X");
            ScaleX.SetEditable(1, true);

            TreeItem ScaleY = TreeScaleParent.CreateChild();
            ScaleY.SetText(1, AttachedInteractable.Scale.Y.ToString());
            ScaleY.SetText(0, "Y");
            ScaleY.SetEditable(1, true);

            TreeItem ScaleZ = TreeScaleParent.CreateChild();
            ScaleZ.SetText(1, AttachedInteractable.Scale.Z.ToString());
            ScaleZ.SetText(0, "Z");
            ScaleZ.SetEditable(1, true);
            #endregion

            TreeItem TreeLabel = extensionRoot.CreateChild();
            TreeLabel.SetText(0, "Display Label");
            TreeLabel.SetText(1, AttachedInteractable.Label);
            TreeLabel.SetEditable(1, true);

            TreeItem TreeTarget = extensionRoot.CreateChild();
            TreeTarget.SetText(0, "Target Object ID");
            TreeTarget.SetText(1, AttachedInteractable.TargetObjectID);
            TreeTarget.SetEditable(1, true);

            //TODO: REFACTOR TO CUSTOM MENU
            TreeItem TreeInteract = extensionRoot.CreateChild();
            TreeInteract.SetText(0, "Interact Type");
            TreeInteract.SetCellMode(1, TreeItem.TreeCellMode.Custom);
            TreeInteract.SetRange(1, (int)InteractableType.Wardrobe);
            TreeInteract.SetText(1, "Mechanical,Sleep,Workbench,Purchase,Wardrobe");
            TreeInteract.SetEditable(1, true);
        }
        private enum TreeTypes
        {
            Id,
            ParentId,
            DisplayLabel,
            TargetObjectId,
            InteractType
        }
        public void HandleItemEdited(object extensionItemObject, EventArgs _)
        {
            var TreeItem = extensionItemObject as TreeItem;
            var editedText = TreeItem.GetText(1);
            var TreeIndex = TreeItem.GetIndex();
            if (TreeItem.GetParent().GetText(0) != "Interactable Size") // special handling since i have a tree in a tree
            {
                switch ((TreeTypes)TreeIndex)
                {
                    case TreeTypes.Id:
                        AttachedInteractable.Name = editedText;
                        AttachedInteractable.ID = editedText;
                        break;
                    case TreeTypes.ParentId:
                        AttachedInteractable.ParentID = editedText;
                        break;
                    case TreeTypes.DisplayLabel:
                        AttachedInteractable.Label = editedText;
                        break;
                    case TreeTypes.TargetObjectId:
                        AttachedInteractable.TargetObjectID = editedText;
                        break;
                    case TreeTypes.InteractType:
                        GD.Print($"Edited Text: {editedText}");
                        AttachedInteractable.InteractType = (InteractableType)TreeItem.GetRange(1);
                        break;
                }
            }
            else
            {
                switch (TreeIndex) // 0 us x, 1 is y, 2 is z, little bit of magic numbers here but i really cant care to add another enum - working with these trees is = annoying.. 
                {
                    case 0:
                        AttachedInteractable.Scale = new Vector3(float.Parse(editedText), AttachedInteractable.Scale.Y, AttachedInteractable.Scale.Z);
                        break;
                    case 1:
                        AttachedInteractable.Scale = new Vector3(AttachedInteractable.Scale.X, float.Parse(editedText), AttachedInteractable.Scale.Z);
                        break;
                    case 2:
                        AttachedInteractable.Scale = new Vector3(AttachedInteractable.Scale.X, AttachedInteractable.Scale.Y, float.Parse(editedText));
                        break;
                }
            }
        }
        public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
    }
}
