using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class HangarDoorLogicPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksHangarDoorLogic AttachedElement;

		public HangarDoorLogicPropertyExtension(StormworksHangarDoorLogic attachedElement)
		{
			AttachedElement = attachedElement;
		}

		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Hangar Door Logic");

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

			TreeItem triggerOnDelay = properties.CreateChild();
			triggerOnDelay.SetText(0, "Trigger On Delay");
			triggerOnDelay.SetText(1, AttachedElement.TriggerOnDelay.ToString());
			triggerOnDelay.SetEditable(1, true);

			TreeItem cooldownTime = properties.CreateChild();
			cooldownTime.SetText(0, "Cooldown Time");
			cooldownTime.SetText(1, AttachedElement.CooldownTime.ToString());
			cooldownTime.SetEditable(1, true);

			TreeItem targets = extensionRoot.CreateChild();
			targets.SetText(0, "Targets");

			for (int i = 0; i < 8; i++)
			{
				TreeItem target = targets.CreateChild();
				target.SetText(0, $"Target ID {i}");
				target.SetText(1, AttachedElement.TargetIds[i] ?? "");
				target.SetEditable(1, true);
			}
		}

		private enum ExtensionRootChildren
		{
			ID,
			ParentID,
			Properties,
			Targets
		}

		private enum PropertyChildren
		{
			TriggerOnDelay,
			CooldownTime
		}

		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();

			if (parentText == "Hangar Door Logic")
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
					case PropertyChildren.TriggerOnDelay:
						AttachedElement.TriggerOnDelay = NumericInput.ReadInt(editedItem, AttachedElement.TriggerOnDelay);
						break;
					case PropertyChildren.CooldownTime:
						AttachedElement.CooldownTime = NumericInput.ReadInt(editedItem, AttachedElement.CooldownTime);
						break;
				}
			}
			else if (parentText == "Targets")
			{
				AttachedElement.TargetIds[index] = editedItem.GetText(1);
			}
		}

		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex)
		{
		}
	}
}