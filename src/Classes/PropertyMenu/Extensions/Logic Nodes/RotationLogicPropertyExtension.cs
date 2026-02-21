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
	public class RotationLogicPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksRotationLogic AttachedElement;
		public RotationLogicPropertyExtension(StormworksRotationLogic attachedElement)
		{
			AttachedElement = attachedElement;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Rotation Logic");

			TreeItem identifier = extensionRoot.CreateChild();
				identifier.SetText(0, "ID");
				identifier.SetText(1, AttachedElement.Name);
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

			TreeItem delta = properties.CreateChild();
				delta.SetText(0, "Rotation Delta");
				var xChild = delta.CreateChild();
				xChild.SetText(0, "X"); xChild.SetEditable(1, true);
				xChild.SetText(1, AttachedElement.RotationDelta.X.ToString());

				var yChild = delta.CreateChild();
				yChild.SetText(0, "Y"); yChild.SetEditable(1, true);
				yChild.SetText(1, AttachedElement.RotationDelta.Y.ToString());

			var zChild = delta.CreateChild();
				zChild.SetText(0, "Z"); zChild.SetEditable(1, true);
				zChild.SetText(1, AttachedElement.RotationDelta.Z.ToString());

			TreeItem ison = properties.CreateChild();
				ison.SetText(0, "Is On");
				ison.SetCellMode(1, TreeItem.TreeCellMode.Check);
				ison.SetChecked(1, AttachedElement.IsOn);
				ison.SetEditable(1, true);

			TreeItem windspeed = properties.CreateChild();
				windspeed.SetText(0, "Use Wind Speed");
				windspeed.SetCellMode(1,TreeItem.TreeCellMode.Check);
				windspeed.SetEditable(1, true);
				windspeed.SetChecked(1, AttachedElement.IsUseWindSpeed);
		}

		private enum ExtensionRootChildren
		{
			ID,
			ParentID
		}
		private enum PropertyChildren
		{
			Target,
			Delta,
			On,
			WindSpeed,
		}
		private enum DeltaChildren
		{
			ChildX,
			ChildY,
			ChildZ
		}

		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();
			if (parentText == "Rotation Logic")
			{
				switch ((ExtensionRootChildren)index)
				{
					case ExtensionRootChildren.ID:
						AttachedElement.Name = editedItem.GetText(1);//HACK: technically if there is already another object with the name, it would set the name in the godot tree to whatever the id is WITH a number. The issue is the tree item's text wont actually update. This is maybe resolved by double setting that tree item like i have here?
						editedItem.SetText(1, AttachedElement.Name);
						break;
					case ExtensionRootChildren.ParentID:
						AttachedElement.ParentId = editedItem.GetText(1); //Issue stated above is not a thing here, since a object can be a parent to multiple objects.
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
					case PropertyChildren.On:
						AttachedElement.IsOn = editedItem.IsChecked(1);
						break;
					case PropertyChildren.WindSpeed:
						AttachedElement.IsUseWindSpeed = editedItem.IsChecked(1);
						break;
						

				}
			}
			else if (parentText == "Rotation Delta")
			{
				switch ((DeltaChildren)index)
				{
					case DeltaChildren.ChildX:
						AttachedElement.RotationDelta = new Vector3(float.Parse(editedItem.GetText(1)), AttachedElement.RotationDelta.Y, AttachedElement.RotationDelta.Z);
						break;
					case DeltaChildren.ChildY:
						AttachedElement.RotationDelta = new Vector3(AttachedElement.RotationDelta.X, float.Parse(editedItem.GetText(1)), AttachedElement.RotationDelta.Z);
						break;
					case DeltaChildren.ChildZ:
						AttachedElement.RotationDelta = new Vector3(AttachedElement.RotationDelta.X, AttachedElement.RotationDelta.Y, float.Parse(editedItem.GetText(1)));
						break;
				}
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex)
		{
		}

	}
}
