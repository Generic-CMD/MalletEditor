using Godot;
using Mallet.src.Classes.Tile;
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

		public override void _ExitTree()
		{
			AssetEditorState.TargetAssetChanged -= NewAssetSelected;
		}
		private void NewAssetSelected(AssetObjectController controller)
		{
			if (prevAsset != null)
			{
				RemoveChild(prevAsset);
				prevAsset.QueueFree();
				prevAsset = null;
			}
			AssetEditorState.CurrentAsset = null;
			if (controller == null) return;
			var assetHolder = MalletAsset.InitializeAsset(controller.AssetSaveFilePath, exposed: true);
			AddChild(assetHolder);
			prevAsset = assetHolder;
			AssetEditorState.CurrentAsset = assetHolder;
		}
	}
}
