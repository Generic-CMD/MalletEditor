using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class LadderPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksLadder AttachedLadder;
		public LadderPropertyExtension(StormworksLadder attachedLadder)
		{
			AttachedLadder = attachedLadder;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Ladder");

			TreeItem fireProperties = extensionRoot.CreateChild();
				fireProperties.SetText(0, "Properties");

			TreeItem magnitude = fireProperties.CreateChild();
				magnitude.SetText(0, "Height");
				magnitude.SetText(1, AttachedLadder.Height.ToString());
				magnitude.SetEditable(1, true);
		}
		private enum PropertyChildren
		{
			Height,
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			var oldHeight = AttachedLadder.Height;
			AttachedLadder.Height = editedItem.GetText(1).ToFloat();
			AttachedLadder.AdjustLadderPosition(oldHeight);
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
