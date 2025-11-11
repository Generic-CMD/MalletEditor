using Godot;
using Mallet.src.Abstract;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.ObjectModels;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class AssetPropertyExtension : IPropertyMenuExtension
	{
		private readonly MalletAsset AttachedAsset;
		private TreeItem UnpackButton;
		public AssetPropertyExtension(MalletAsset attachedAsset)
		{
			AttachedAsset = attachedAsset;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Mallet Asset");
			TreeItem identifier = extensionRoot.CreateChild();
			identifier.SetText(0, "Asset Name");
			identifier.SetText(1, AttachedAsset.Name);

			UnpackButton = extensionRoot.CreateChild();
			UnpackButton.SetText(0,"Unpack Asset");
			UnpackButton.AddButton(0,GD.Load<Texture2D>("res://icons/unpack_icon.svg"), 1);
		}

		public void HandleItemEdited(TreeItem editedItem) {}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex)
		{ 
			if (clickedButton == UnpackButton)
			{
				GD.Print("Button pressed");
				AttachedAsset.UnpackAsset();
			}
		}
	}
}
 