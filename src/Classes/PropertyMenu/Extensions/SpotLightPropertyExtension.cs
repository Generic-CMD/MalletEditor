using System;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class SpotLightPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksSpotLight AttachedLight;
		private enum TreeItems
		{
			ColorButton,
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

			TreeItem TreeRange = extensionRoot.CreateChild();
			TreeRange.SetText(0, "Range");
			TreeRange.SetText(1, AttachedLight.LightRange.ToString());
			TreeRange.SetEditable(1, true);

			TreeItem TreeFOV = extensionRoot.CreateChild();
			TreeFOV.SetText(0, "FOV");
			TreeFOV.SetText(1, AttachedLight.LightFOV.ToString());
			TreeFOV.SetEditable(1, true);
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
		public void HandleItemEdited(TreeItem editedItem)
		{
			int index = editedItem.GetIndex();
			string editedText = editedItem.GetText(1);
			switch ((TreeItems)index)
			{
				case TreeItems.Range:
					float newRange;
					bool parseRangeSuccess = float.TryParse(editedText, out newRange);
					if (!parseRangeSuccess)
					{
						//Reset if invalid.
						editedItem.SetText(1, AttachedLight.LightRange.ToString());
						break;
					}
					AttachedLight.LightRange = newRange;
					//TODO: This should be handled by something like a "SetRange" method or a setter on LightRange
					throw new NotImplementedException("Spotlight set range");
				case TreeItems.FieldOfView:
					float newFov;
					bool parseFovSuccess = float.TryParse(editedText, out newFov);
					if (!parseFovSuccess)
					{
						//Reset if invalid.
						editedItem.SetText(1, AttachedLight.LightFOV.ToString());
						break;
					}
					AttachedLight.LightFOV = newFov;
					throw new NotImplementedException("Spotlight set fov");
			}
		}
	}
}
