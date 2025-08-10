using System;
using Gizmo3DPlugin;
using Godot;

public partial class EditorToolBar : VFlowContainer
{
    private Button move;
    private Button rotate;
    private Button scale;
    private Button pen;
    private Button tree;
    private Button array;
    private Gizmo3D gizmo;
    //private Button CurrentlySelectedButton; 
    public override void _Ready()
    {

        gizmo = GetNode<Gizmo3D>("/root/Root/Gizmo3D");

        move = GetNode<Button>("move");
        rotate = GetNode<Button>("rotate");
        scale = GetNode<Button>("scale");
        pen = GetNode<Button>("pen");
        tree = GetNode<Button>("tree");
        array = GetNode<Button>("array");

        move.Pressed += MoveSelected;
        rotate.Pressed += RotateSelected;
        scale.Pressed += ScaleSelected;
        pen.Pressed += PenSelected;
        tree.Pressed += TreeSelected;
        array.Pressed += ArraySelected;

        gizmo.Mode = Gizmo3D.ToolMode.Move;
    }

    private void MoveSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Move;
    }

    private void RotateSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Rotate;
    }

    private void ScaleSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Scale;
    }

    private void PenSelected()
    {

    }

    private void TreeSelected()
    {

    }

    private void ArraySelected()
    {

    }
}
