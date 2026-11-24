using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions.Lights
{
	public class OmniLightPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksOmniLight AttachedLight;
		private enum TreeItems
		{
			RadiusField
		}
		public OmniLightPropertyExtension(StormworksOmniLight attachedLight)
		{
			AttachedLight = attachedLight;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Omni Light");
			var radiusItem = extensionRoot.CreateChild();
			radiusItem.SetText(0, "Radius");
			radiusItem.SetEditable(0, false);
			radiusItem.SetText(1, AttachedLight.Radius.ToString());
			radiusItem.SetEditable(1, true);
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			int index = editedItem.GetIndex();
			switch ((TreeItems)index)
			{
				case TreeItems.RadiusField:
					float outRadius = NumericInput.ReadFloat(editedItem, AttachedLight.Radius);
					AttachedLight.FromRadius(outRadius);
					break;
			}

		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
