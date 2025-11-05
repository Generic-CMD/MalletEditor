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
			GD.Print($"New Asset Selected! Path: {controller.AssetSaveFilePath}");
			if (prevAsset != null)
			{
				RemoveChild(prevAsset);
				prevAsset.QueueFree();
				prevAsset = null;
			}
			if (controller == null) return;
			var assetHolder = new MalletAsset(controller.AssetSaveFilePath, controller.Name)
			{
				IsSelectable = true,
				Name = controller.Name,
			};
			GD.Print(assetHolder);
			AddChild(assetHolder);
			prevAsset = assetHolder;
			AssetEditorState.CurrentAsset = assetHolder;
		}
	}
}
