using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class FirePropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksFire AttachedFire;
		public FirePropertyExtension(StormworksFire attachedFire)
		{
			AttachedFire = attachedFire;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Fire");

			TreeItem magnitude = extensionRoot.CreateChild();
			magnitude.SetText(0, "Magnitude");
			magnitude.SetText(1, AttachedFire.Magnitude.ToString());
			magnitude.SetEditable(1, true);

			TreeItem size = extensionRoot.CreateChild();
			size.SetText(0, "Size");
			size.SetText(1, AttachedFire.Size.ToString());
			size.SetEditable(1, true);
		}
		private enum PropertyChildren
		{
			Magnitude,
			Size,
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();
			switch ((PropertyChildren)index)
			{
				case PropertyChildren.Magnitude:
					AttachedFire.Magnitude = NumericInput.ReadFloat(editedItem, AttachedFire.Magnitude);
					break;
				case PropertyChildren.Size:
					AttachedFire.Size = NumericInput.ReadFloat(editedItem, AttachedFire.Size);
					AttachedFire.BuildRepresentation();
					if (AttachedFire.ColliderBody != null) AttachedFire.BuildCollider();
					break;
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
