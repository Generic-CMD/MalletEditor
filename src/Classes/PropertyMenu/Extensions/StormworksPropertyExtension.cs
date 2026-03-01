using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Tile;
using Mallet.src.Enum;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class StormworksPropertyExtension(IStormworksLike target) : IPropertyMenuExtension
	{
		private readonly IStormworksLike Target = target;
		private enum ExtensionRootChildren
		{
			IdElement,
			ParentIdElement,
			SeasonalFlagElement
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Stormworks Object");

			TreeItem id = extensionRoot.CreateChild();
			id.SetText(0, "Id");
			id.SetText(1, Target.Id);
			id.SetEditable(1, true);

			TreeItem parentId = extensionRoot.CreateChild();
			parentId.SetText(0, "Parent Id");
			parentId.SetText(1, Target.ParentId);
			parentId.SetEditable(1, true);

			TreeItem seasonalFlags = extensionRoot.CreateChild();
			seasonalFlags.SetText(0, "Seasonal Flag");
			seasonalFlags.SetCellMode(1, TreeItem.TreeCellMode.Range);
			seasonalFlags.SetText(1, "None,Christmas,Halloween");
			seasonalFlags.SetEditable(1, true);
			seasonalFlags.SetRange(1, (double)Target.SeasonalFlag);

		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			int index = editedItem.GetIndex();
			switch ((ExtensionRootChildren)index)
			{
				case ExtensionRootChildren.IdElement:
					Target.Id = editedItem.GetText(1);
					break;
				case ExtensionRootChildren.ParentIdElement:
					Target.ParentId = editedItem.GetText(1);
					break;
				case ExtensionRootChildren.SeasonalFlagElement:
					var newFlag = (int)editedItem.GetRange(1);
					Target.SeasonalFlag = (SeasonalFlagType)newFlag;
					break;
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
