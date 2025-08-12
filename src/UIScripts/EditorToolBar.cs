using System;
using Gizmo3DPlugin;
using Godot;
using Mallet.src.Classes.Editor;
using static Gizmo3DPlugin.Gizmo3D;

public partial class EditorToolBar : VFlowContainer
{
    private Button move;
    private Button rotate;
    private Button scale;
    private Button pen;
    private Button tree;
    private Button array;
    private Gizmo3D gizmo;
    Node3D ToolNode;
    TreeBrush TreeTool;
    private TileCacheGlobal globalVars;
    //private Button CurrentlySelectedButton; 
    public override void _Ready()
    {
        globalVars = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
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

        ToolNode = GetNode<Node3D>("/root/Root/Tools/");
        TreeTool = ToolNode.GetNode<TreeBrush>("TreeBrush");
    }

    private void MoveSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Move;
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.None;
    }

    private void RotateSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Rotate;
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.None;
    }

    private void ScaleSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Scale;
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.None;
    }

    private void PenSelected()
    {

    }

    private void TreeSelected()
    {
        //MAKE DESLECT IN THE FUTURE
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.Tree;
        TreeTool.UpdateToolMenu(GetNode<PanelContainer>("/root/Root/CanvasLayer/ToolConfig/"));
        TreeTool.CreateBrushArea();
    }

    private void ArraySelected()
    {

    }
}
