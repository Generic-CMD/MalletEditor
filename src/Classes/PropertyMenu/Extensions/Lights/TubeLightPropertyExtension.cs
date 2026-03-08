using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions.Lights
{
	public class TubeLightPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksTubeLight AttachedLight;
		private enum TreeItems
		{
			RadiusField,
			LengthField,
		}
		public TubeLightPropertyExtension(StormworksTubeLight attachedLight)
		{
			AttachedLight = attachedLight;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Tube Light");
			extensionRoot.SetEditable(0, false);
			var radiusItem = extensionRoot.CreateChild();
			radiusItem.SetText(0, "Radius");
			radiusItem.SetEditable(0, false);
			radiusItem.SetText(1, AttachedLight.Radius.ToString());
			radiusItem.SetEditable(1, true);
			var lengthItem = extensionRoot.CreateChild();
			lengthItem.SetText(0, "Length");
			lengthItem.SetEditable(0, false);
			lengthItem.SetText(1, AttachedLight.Length.ToString());
			lengthItem.SetEditable(1, true);
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			int index = editedItem.GetIndex();
			string editedText = editedItem.GetText(1);
			switch ((TreeItems)index)
			{
				case TreeItems.RadiusField:
					if (!float.TryParse(editedText, out float outRadius))
					{
						editedItem.SetText(1, AttachedLight.Radius.ToString());
						break;
					}
					AttachedLight.FromRadiusLength(outRadius, AttachedLight.Length);
					break;
				case TreeItems.LengthField:
					if (!float.TryParse(editedText, out float outLength))
					{
						editedItem.SetText(1, AttachedLight.Length.ToString());
						break;
					}
					AttachedLight.FromRadiusLength(AttachedLight.Radius, outLength);
					break;
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}