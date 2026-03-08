using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.Tile;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class StormworksTilePropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksTile AttachedTile;
		public StormworksTilePropertyExtension(StormworksTile attachedTile)
		{
			AttachedTile = attachedTile;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Tile Properties");

			var isIsland = extensionRoot.CreateChild();
			isIsland.SetText(0, "Is Island"); isIsland.SetCellMode(1, TreeItem.TreeCellMode.Check); isIsland.SetEditable(1, true);
			isIsland.SetChecked(1, AttachedTile.IsIsland);

			var tileType = extensionRoot.CreateChild();
			tileType.SetText(0, "Tile Type"); tileType.SetCellMode(1, TreeItem.TreeCellMode.Range); tileType.SetText(1,"0,1,2"); tileType.SetEditable(1, true);
			tileType.SetRange(1, AttachedTile.TileType);

			var purchaseable = extensionRoot.CreateChild();
			purchaseable.SetText(0, "Is Purchaseable"); purchaseable.SetCellMode(1, TreeItem.TreeCellMode.Check); purchaseable.SetEditable(1, true);
			purchaseable.SetChecked(1,AttachedTile.IsPurchaseable);

			if (AttachedTile.IsPurchaseable)
			{
				var cost = purchaseable.CreateChild();
				cost.SetText(0, "Purchase Cost"); cost.SetEditable(1, true);
				cost.SetText(1, AttachedTile.PurchaseCost.ToString());
			}


			var floorHeight = extensionRoot.CreateChild();
			floorHeight.SetText(0, "Sea Floor Height"); floorHeight.SetEditable(1, true);
			floorHeight.SetText(1, AttachedTile.SeaFloorHeight.ToString());

		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			throw new NotImplementedException();
		}

		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex){}


	}
}
