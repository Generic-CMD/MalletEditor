using Gizmo3DPlugin;
using Godot;
using System;

public partial class Toolbar : VBoxContainer
{
    private TextureButton moveB;
    private TextureButton rotateB;
    private TextureButton scaleB;
    private Gizmo3D gizmo;

    public override void _Ready()
    {
        moveB = GetNode<TextureButton>("move_button");
        moveB.Pressed += MoveToggle;
        rotateB = GetNode<TextureButton>("rotate_button");
        rotateB.Pressed += RotateToggle;
        scaleB = GetNode<TextureButton>("scale_button");
        scaleB.Pressed += ScaleToggle;
        gizmo = GetNode<Gizmo3D>("/root/Root/Gizmo3D");
        gizmo.Mode = Gizmo3D.ToolMode.Move;
    }

    private void MoveToggle()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Move;
    }
    private void RotateToggle()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Rotate;
    }
    private void ScaleToggle()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Scale;
    }
}
