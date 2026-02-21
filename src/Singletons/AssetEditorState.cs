using System;
using Godot;
using Mallet.src.Classes.Tile;

namespace Mallet.src.Singletons
{
    public static class AssetEditorState
    {
        public static AssetObjectController SelectedAsset { get; set; }
		
		public static MalletAsset CurrentAsset { get; set; }	

        public static event Action<AssetObjectController> TargetAssetChanged;
        public static void NotifyTargetAssetChanged(AssetObjectController Asset)
        {
            SelectedAsset = Asset;
            TargetAssetChanged.Invoke(Asset);
        }

		public static event Action<AssetObjectController> RequestToAddAsset;
		public static void NotifyRequestToAddAsset(AssetObjectController Asset)
		{
			RequestToAddAsset.Invoke(Asset);
		}
        //TODO: error handling/error screen if this doesnt exist
        public static string AssetStorageDirectory = ProjectSettings.GlobalizePath($"user://projects/{EditorState.ActiveProjectName}/assets/");
    }
}
