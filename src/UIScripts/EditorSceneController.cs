using Godot;
using System;
using Mallet.src.Singletons;
//TODO: Rename
public partial class EditorSceneController : OptionButton
{
    private Node3D EditorScene;
    private Node3D AssetScene;
    private MeshInstance3D GridFilter;
    private Godot.Environment WorldEnvironment;
    private Camera3D EditorCamera;
    private Control AssetManagerUI;
    private enum EditorSceneStates
    {
        Main,
        AssetEditor
    }
    
    public override void _Ready()
    {
        EditorCamera = GetViewport().GetCamera3D();
        GridFilter = EditorCamera.GetNode<MeshInstance3D>("GridView");
        WorldEnvironment = GetViewport().GetWorld3D().Environment;
        EditorScene = GetNode<Node3D>("/root/Root/EditorRoot");
        AssetScene = GetNode<Node3D>("/root/Root/AssetEditorRoot");
        AssetManagerUI = GetNode<Control>("/root/Root/MainEditorUI/RightScreenPanel/HBoxContainer/BackgroundPanel/VBoxContainer/AssetManagerContainer");
        ItemSelected += NewStateSelected;

    }
    public void NewStateSelected(long index)
    {
        switch ((EditorSceneStates)index)
        {
            case EditorSceneStates.AssetEditor:
                SuspendArtificalScene(EditorScene);
                ActivateArtificalScene(AssetScene);
                GridFilter.Visible = true;
                //AssetManagerUI.Visible = false;
                WorldEnvironment.BackgroundMode = Godot.Environment.BGMode.Color;
                WorldEnvironment.BackgroundColor = new Color("4a4a4a");
                EditorCamera.GetParent<Node3D>().RotationDegrees = new Vector3(-45, 0, 0);
                EditorCamera.Position = new Vector3(0, 0, 30);
                EditorState.Zoom = 30;
                Node3D CameraTarget = EditorCamera.GetParent().GetParent<Node3D>();
                CameraTarget.Position = new Vector3(0, 0, 0);
                break;
            case EditorSceneStates.Main:
                SuspendArtificalScene(AssetScene);
                ActivateArtificalScene(EditorScene);
                //AssetManagerUI.Visible = true;
                GridFilter.Visible = false;
                WorldEnvironment.BackgroundMode = Godot.Environment.BGMode.Sky;
                break;
        }
    }
    private void SuspendArtificalScene(Node3D node)
    {
        node.Visible = false;
        node.ProcessMode = Node.ProcessModeEnum.Disabled;
    }
    private void ActivateArtificalScene(Node3D node)
    {
        node.Visible = true;
        node.ProcessMode = Node.ProcessModeEnum.Inherit;
        ProjectState.NotifyArtSceneChanged(node);
    }
}
