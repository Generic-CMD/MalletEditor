using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class DoorLogicPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksDoorLogic AttachedElement;

		public DoorLogicPropertyExtension(StormworksDoorLogic attachedElement)
		{
			AttachedElement = attachedElement;
		}

		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Door Logic");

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

			TreeItem targetA = properties.CreateChild();
			targetA.SetText(0, "Target A");
			targetA.SetText(1, AttachedElement.TargetA);
			targetA.SetEditable(1, true);

			TreeItem targetB = properties.CreateChild();
			targetB.SetText(0, "Target B");
			targetB.SetText(1, AttachedElement.TargetB);
			targetB.SetEditable(1, true);

			TreeItem targetMovable = properties.CreateChild();
			targetMovable.SetText(0, "Target Movable");
			targetMovable.SetText(1, AttachedElement.TargetMovable);
			targetMovable.SetEditable(1, true);

			TreeItem animDuration = properties.CreateChild();
			animDuration.SetText(0, "Anim Duration");
			animDuration.SetText(1, AttachedElement.AnimDuration.ToString());
			animDuration.SetEditable(1, true);

			TreeItem animDelay = properties.CreateChild();
			animDelay.SetText(0, "Anim Delay");
			animDelay.SetText(1, AttachedElement.AnimDelay.ToString());
			animDelay.SetEditable(1, true);

			TreeItem animDelayBack = properties.CreateChild();
			animDelayBack.SetText(0, "Anim Delay Back");
			animDelayBack.SetText(1, AttachedElement.AnimDelayBack.ToString());
			animDelayBack.SetEditable(1, true);

			TreeItem isOn = properties.CreateChild();
			isOn.SetText(0, "Is On");
			isOn.SetCellMode(1, TreeItem.TreeCellMode.Check);
			isOn.SetChecked(1, AttachedElement.IsOn);
			isOn.SetEditable(1, true);

			TreeItem behavior = properties.CreateChild();
			behavior.SetText(0, "Behavior");
			behavior.SetCellMode(1, TreeItem.TreeCellMode.Range);
			behavior.SetText(1, "Play Once,Oscillate");
			behavior.SetRangeConfig(1, 0, 1, 1);
			behavior.SetRange(1, AttachedElement.Behavior);
			behavior.SetEditable(1, true);
		}

		private enum ExtensionRootChildren
		{
			ID,
			ParentID
		}

		private enum PropertyChildren
		{
			TargetA,
			TargetB,
			TargetMovable,
			AnimDuration,
			AnimDelay,
			AnimDelayBack,
			IsOn,
			Behavior
		}

		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();

			if (parentText == "Door Logic")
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
					case PropertyChildren.TargetA:
						AttachedElement.TargetA = editedItem.GetText(1);
						break;
					case PropertyChildren.TargetB:
						AttachedElement.TargetB = editedItem.GetText(1);
						break;
					case PropertyChildren.TargetMovable:
						AttachedElement.TargetMovable = editedItem.GetText(1);
						break;
					case PropertyChildren.AnimDuration:
						AttachedElement.AnimDuration = NumericInput.ReadInt(editedItem, AttachedElement.AnimDuration);
						break;
					case PropertyChildren.AnimDelay:
						AttachedElement.AnimDelay = NumericInput.ReadInt(editedItem, AttachedElement.AnimDelay);
						break;
					case PropertyChildren.AnimDelayBack:
						AttachedElement.AnimDelayBack = NumericInput.ReadInt(editedItem, AttachedElement.AnimDelayBack);
						break;
					case PropertyChildren.IsOn:
						AttachedElement.IsOn = editedItem.IsChecked(1);
						break;
					case PropertyChildren.Behavior:
						AttachedElement.Behavior = (int)editedItem.GetRange(1);
						break;
				}
			}
		}

		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex)
		{
		}
	}
}