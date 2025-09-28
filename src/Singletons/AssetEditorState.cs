using System;
using Godot;

namespace Mallet.src.Singletons
{
    public static class AssetEditorState
    {
        public static AssetObjectController SelectedAsset { get; set; }

        public static event Action<AssetObjectController> TargetAssetChanged;
        public static void NotifyTargetAssetChanged(AssetObjectController Asset)
        {
            SelectedAsset = Asset;
            TargetAssetChanged.Invoke(Asset);
        }
        //TODO: error handling/error screen if this doesnt exist
        public static string AssetStorageDirectory = ProjectSettings.GlobalizePath($"user://projects/{EditorState.ActiveProjectName}/assets/");
    }
}
