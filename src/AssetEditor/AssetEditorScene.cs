using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Singletons;

namespace Mallet.src.AssetEditor
{
	[GlobalClass]
	public partial class AssetEditorScene : Node3D
	{
		MalletAsset prevAsset;
		public override void _Ready()
		{
			AssetEditorState.TargetAssetChanged += NewAssetSelected;
		}

		private void NewAssetSelected(AssetObjectController controller)
		{
			if (prevAsset != null)
			{
				RemoveChild(prevAsset);
				prevAsset.QueueFree();
				prevAsset = null;
			}
			var assetHolder = new MalletAsset()
			{
				assetFilePath = controller.AssetSaveFilePath,
				IsSelectable = false,
			};
			AddChild(assetHolder);
			AssetEditorState.CurrentAsset = assetHolder;
		}
	}
}
