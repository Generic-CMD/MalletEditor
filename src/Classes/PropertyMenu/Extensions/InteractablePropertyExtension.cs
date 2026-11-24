using System;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class InteractablePropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksInteractable AttachedInteractable;
		private enum TreeTypes
		{
			InteractableSize,
			DisplayLabel,
			TargetObjectId,
			InteractType
		}
		public InteractablePropertyExtension(StormworksInteractable interactable)
		{
			AttachedInteractable = interactable;
		}
		private TreeItem ScaleX, ScaleY, ScaleZ; //TODO: potentially avoid promoting these to global variables, but needed atm for transform handling
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Interactable");

			#region Scale Specific Tree


			TreeItem TreeScaleParent = extensionRoot.CreateChild();
			TreeScaleParent.SetText(0, "Interactable Size");
			ScaleX = TreeScaleParent.CreateChild();
			ScaleX.SetText(1, AttachedInteractable.Scale.X.ToString());
			ScaleX.SetText(0, "X");
			ScaleX.SetEditable(1, true);

			ScaleY = TreeScaleParent.CreateChild();
			ScaleY.SetText(1, AttachedInteractable.Scale.Y.ToString());
			ScaleY.SetText(0, "Y");
			ScaleY.SetEditable(1, true);

			ScaleZ = TreeScaleParent.CreateChild();
			ScaleZ.SetText(1, AttachedInteractable.Scale.Z.ToString());
			ScaleZ.SetText(0, "Z");
			ScaleZ.SetEditable(1, true);

			//need to do this since the size is practically a transform element
			AttachedInteractable.LocalTransformChanged += HandleScaleChange;
			#endregion

			TreeItem TreeLabel = extensionRoot.CreateChild();
			TreeLabel.SetText(0, "Display Label");
			TreeLabel.SetText(1, AttachedInteractable.Label);
			TreeLabel.SetEditable(1, true);

			TreeItem TreeTarget = extensionRoot.CreateChild();
			TreeTarget.SetText(0, "Target Object ID");
			TreeTarget.SetText(1, AttachedInteractable.TargetObjectId);
			TreeTarget.SetEditable(1, true);

			//TODO: REFACTOR TO CUSTOM MENU
			TreeItem TreeInteract = extensionRoot.CreateChild();
			TreeInteract.SetText(0, "Interact Type");
			TreeInteract.SetCellMode(1, TreeItem.TreeCellMode.Range);
			TreeInteract.SetText(1, "Mechanical,Sleep,Workbench,Purchase,Wardrobe");
			TreeInteract.SetEditable(1, true);
			TreeInteract.SetRange(1, (int)AttachedInteractable.InteractType);
		}
		public void HandleScaleChange(object sender, EventArgs e)
		{
			ScaleX.SetText(1, AttachedInteractable.Scale.X.ToString());
			ScaleY.SetText(1, AttachedInteractable.Scale.Y.ToString());
			ScaleZ.SetText(1, AttachedInteractable.Scale.Z.ToString());
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			var editedText = editedItem.GetText(1);
			var TreeIndex = editedItem.GetIndex();
			if (editedItem.GetParent().GetText(0) != "Interactable Size") // special handling since i have a tree in a tree
			{
				switch ((TreeTypes)TreeIndex)
				{
					case TreeTypes.DisplayLabel:
						AttachedInteractable.Label = editedText;
						break;
					case TreeTypes.TargetObjectId:
						GD.Print($"Edited Text In TARGET: {editedText}");
						AttachedInteractable.TargetObjectId = editedText;
						break;
					case TreeTypes.InteractType:
						GD.Print($"Edited Text IN INTERACT: {editedText}");
						AttachedInteractable.InteractType = (InteractableType)editedItem.GetRange(1);
						break;
				}
			}
			else
			{
				GD.Print($"tree index: {TreeIndex} ");
				switch (TreeIndex) // 0 us x, 1 is y, 2 is z, little bit of magic numbers here but i really cant care to add another enum - working with these trees is = annoying.. 
				{
					case 0:
						AttachedInteractable.Scale = new Vector3(NumericInput.ReadFloat(editedItem, AttachedInteractable.Scale.X), AttachedInteractable.Scale.Y, AttachedInteractable.Scale.Z);
						break;
					case 1:
						AttachedInteractable.Scale = new Vector3(AttachedInteractable.Scale.X, NumericInput.ReadFloat(editedItem, AttachedInteractable.Scale.Y), AttachedInteractable.Scale.Z);
						break;
					case 2:
						AttachedInteractable.Scale = new Vector3(AttachedInteractable.Scale.X, AttachedInteractable.Scale.Y, NumericInput.ReadFloat(editedItem, AttachedInteractable.Scale.Z));
						break;
				}
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }

		public void Dispose()
		{
			AttachedInteractable.LocalTransformChanged -= HandleScaleChange;
		}
	}
}
