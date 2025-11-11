using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using System;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class OmniLightPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksOmniLight AttachedLight;
		private enum TreeItems
		{
			SetColorButton,
            RadiusField,
            IdField,
			ParentIdField
		}
		public OmniLightPropertyExtension (StormworksOmniLight attachedLight)
		{
			AttachedLight = attachedLight;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0,"Omni Light");
			extensionRoot.SetEditable(0, false);

			var radiusItem = extensionRoot.CreateChild();
			radiusItem.SetText(0, "Radius");
			radiusItem.SetEditable(0, false);
			radiusItem.SetText(1, AttachedLight.Radius.ToString());
			radiusItem.SetEditable(1, true);

			var idItem = extensionRoot.CreateChild();
			idItem.SetText(0, "Id");
			idItem.SetEditable(0, false);
			idItem.SetText(1, AttachedLight.Name);
            idItem.SetEditable(1, true);
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
            int index = editedItem.GetIndex();
			string editedText = editedItem.GetText(1);
			switch ((TreeItems)index)
			{
				case TreeItems.RadiusField:
					float outRadius;
					bool parseSuccess = float.TryParse(editedText, out outRadius);
					if (!parseSuccess)
					{
						//Reset to the previous value if invalid.
						editedItem.SetText(1,AttachedLight.Radius.ToString());
						break;
					}
					AttachedLight.SetRadius(outRadius);
					break;
				case TreeItems.IdField:
					AttachedLight.Name = editedText;
					break;
				case TreeItems.ParentIdField:
					AttachedLight.ParentId = editedText;
					break;
			}
        }
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) {}
	}
}
