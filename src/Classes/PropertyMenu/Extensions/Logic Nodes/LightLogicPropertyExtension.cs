using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class LightLogicPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksLightLogic AttachedElement;
		public LightLogicPropertyExtension(StormworksLightLogic attachedElement)
		{
			AttachedElement = attachedElement;
		}

		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Light Logic");

			TreeItem identifier = extensionRoot.CreateChild();
			identifier.SetText(0, "ID");
			identifier.SetText(1, AttachedElement.Id);
			identifier.SetEditable(1, true);

			TreeItem parent = extensionRoot.CreateChild();
			parent.SetText(0, "Parent ID");
			parent.SetText(1, AttachedElement.ParentId);
			parent.SetEditable(1, true);

			TreeItem properties = extensionRoot.CreateChild();
			properties.SetText(0, "Properties");

			TreeItem target = properties.CreateChild();
			target.SetText(0, "Target");
			target.SetText(1, AttachedElement.Target);
			target.SetEditable(1, true);

			TreeItem isOn = properties.CreateChild();
			isOn.SetText(0, "Is On");
			isOn.SetCellMode(1, TreeItem.TreeCellMode.Check);
			isOn.SetChecked(1, AttachedElement.IsOn);
			isOn.SetEditable(1, true);

			TreeItem isFlashing = properties.CreateChild();
			isFlashing.SetText(0, "Is Flashing");
			isFlashing.SetCellMode(1, TreeItem.TreeCellMode.Check);
			isFlashing.SetChecked(1, AttachedElement.IsFlashing);
			isFlashing.SetEditable(1, true);

			TreeItem flickerDuration = properties.CreateChild();
			flickerDuration.SetText(0, "Flicker Duration");
			flickerDuration.SetText(1, AttachedElement.FlickerDuration.ToString());
			flickerDuration.SetEditable(1, true);

			TreeItem flashOnDuration = properties.CreateChild();
			flashOnDuration.SetText(0, "Flash On Duration");
			flashOnDuration.SetText(1, AttachedElement.FlashOnDuration.ToString());
			flashOnDuration.SetEditable(1, true);

			TreeItem flashOffDuration = properties.CreateChild();
			flashOffDuration.SetText(0, "Flash Off Duration");
			flashOffDuration.SetText(1, AttachedElement.FlashOffDuration.ToString());
			flashOffDuration.SetEditable(1, true);
		}

		private enum ExtensionRootChildren
		{
			ID,
			ParentID
		}

		private enum PropertyChildren
		{
			Target,
			IsOn,
			IsFlashing,
			FlickerDuration,
			FlashOnDuration,
			FlashOffDuration,
		}

		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();

			if (parentText == "Light Logic")
			{
				switch ((ExtensionRootChildren)index)
				{
					case ExtensionRootChildren.ID:
						AttachedElement.Name = editedItem.GetText(1);
						AttachedElement.Id = editedItem.GetText(1);
						editedItem.SetText(1, AttachedElement.Name);
						break;
					case ExtensionRootChildren.ParentID:
						AttachedElement.ParentId = editedItem.GetText(1);
						break;
				}
			}
			else if (parentText == "Properties")
			{
				switch ((PropertyChildren)index)
				{
					case PropertyChildren.Target:
						AttachedElement.Target = editedItem.GetText(1);
						break;
					case PropertyChildren.IsOn:
						AttachedElement.IsOn = editedItem.IsChecked(1);
						break;
					case PropertyChildren.IsFlashing:
						AttachedElement.IsFlashing = editedItem.IsChecked(1);
						break;
					case PropertyChildren.FlickerDuration:
						AttachedElement.FlickerDuration = NumericInput.ReadFloat(editedItem, AttachedElement.FlickerDuration);
						break;
					case PropertyChildren.FlashOnDuration:
						AttachedElement.FlashOnDuration = NumericInput.ReadFloat(editedItem, AttachedElement.FlashOnDuration);
						break;
					case PropertyChildren.FlashOffDuration:
						AttachedElement.FlashOffDuration = NumericInput.ReadFloat(editedItem, AttachedElement.FlashOffDuration);
						break;
				}
			}
		}

		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex)
		{
		}
	}
}