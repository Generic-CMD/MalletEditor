using Godot;
using Mallet.src.Abstract;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class DummyPropertyExtension : IPropertyMenuExtension
	{
		public void GetPropertyExtension(TreeItem extensionRoot) { }
		public void HandleItemEdited(TreeItem editedItem) { }
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
