using Godot;

namespace Mallet.src.Abstract
{
	public interface IPropertyMenuExtension
	{
		public void GetPropertyExtension(TreeItem extensionRoot);
		public void HandleItemEdited(TreeItem editedItem);
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex);

		public virtual void Dispose() { }
	}
}
