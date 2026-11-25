using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class MineralPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksMineral AttachedMineral;
		public MineralPropertyExtension(StormworksMineral attachedMineral)
		{
			AttachedMineral = attachedMineral;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Mineral");

			TreeItem oreType = extensionRoot.CreateChild();
			oreType.SetText(0, "Ore Type");
			oreType.SetCellMode(1, TreeItem.TreeCellMode.Range);
			oreType.SetText(1, $"Coal,Iron,Aluminum,Gold,GoldRichDirt,Uranium");
			oreType.SetEditable(1, true);
			oreType.SetRange(1, AttachedMineral.OreType);

		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			AttachedMineral.OreType = (int)editedItem.GetRange(1);
			AttachedMineral.SetMineralMesh();
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
