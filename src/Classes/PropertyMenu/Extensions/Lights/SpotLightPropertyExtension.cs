using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions.Lights
{
	public class SpotLightPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksSpotLight AttachedLight;
		private enum TreeItems
		{
			Range,
			FieldOfView
		}
		public SpotLightPropertyExtension(StormworksSpotLight spotlight)
		{
			AttachedLight = spotlight;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Spot Light");
			TreeItem treeRange = extensionRoot.CreateChild();
			treeRange.SetText(0, "Range");
			treeRange.SetText(1, AttachedLight.LightRange.ToString());
			treeRange.SetEditable(1, true);
			TreeItem treeFov = extensionRoot.CreateChild();
			treeFov.SetText(0, "FOV");
			treeFov.SetText(1, AttachedLight.LightFOV.ToString());
			treeFov.SetEditable(1, true);
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			int index = editedItem.GetIndex();
			string editedText = editedItem.GetText(1);
			switch ((TreeItems)index)
			{
				case TreeItems.Range:
					float newRange;
					if (!float.TryParse(editedText, out newRange))
					{
						editedItem.SetText(1, AttachedLight.LightRange.ToString());
						break;
					}
					AttachedLight.FromRangeFov(newRange, AttachedLight.LightFOV);
					break;
				case TreeItems.FieldOfView:
					float newFov;
					if (!float.TryParse(editedText, out newFov))
					{
						editedItem.SetText(1, AttachedLight.LightFOV.ToString());
						break;
					}
					AttachedLight.FromRangeFov(AttachedLight.LightRange, newFov);
					break;
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}