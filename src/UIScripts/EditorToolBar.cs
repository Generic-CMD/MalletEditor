using System;
using Gizmo3DPlugin;
using Godot;
using Mallet.src.Abstract;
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
    Node3D CurrentTool;
    PanelContainer InfoContainer;
    private TileCacheGlobal globalVars;
    //private Button CurrentlySelectedButton; 
    public override void _Ready()
    {
        globalVars = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        gizmo = GetNode<Gizmo3D>("/root/Root/Gizmo3D");
        InfoContainer = GetNode<PanelContainer>("/root/Root/CanvasLayer/ToolConfig/");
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
        var OldTool = CurrentTool as IEditorTool;
        OldTool?.CloseToolMenu(InfoContainer);
        gizmo.Mode = Gizmo3D.ToolMode.Move;
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.Transform;
    }

    private void RotateSelected()
    {
        var OldTool = CurrentTool as IEditorTool;
        OldTool?.CloseToolMenu(InfoContainer);
        gizmo.Mode = Gizmo3D.ToolMode.Rotate;
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.Transform;
    }

    private void ScaleSelected()
    {
        var OldTool = CurrentTool as IEditorTool;
        OldTool?.CloseToolMenu(InfoContainer);
        gizmo.Mode = Gizmo3D.ToolMode.Scale;
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.Transform;
    }

    private void PenSelected()
    {
        var OldTool = CurrentTool as IEditorTool;
        OldTool?.CloseToolMenu(InfoContainer);
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.Pen;
    }

    private void TreeSelected()
    {
        var OldTool = CurrentTool as IEditorTool;
        OldTool?.CloseToolMenu(InfoContainer);

        //MAKE DESLECT IN THE FUTURE
        if (globalVars.ActiveTool == Mallet.src.Enum.ToolType.Tree)
        {
            return;
        }
        CurrentTool = TreeTool;
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.Tree;
        
        TreeTool.UpdateToolMenu(GetNode<PanelContainer>("/root/Root/CanvasLayer/ToolConfig/"));
        TreeTool.CreateBrushArea();
    }

    private void ArraySelected()
    {
        var OldTool = CurrentTool as IEditorTool;
        OldTool.CloseToolMenu(InfoContainer);
        globalVars.ActiveTool = Mallet.src.Enum.ToolType.Array;
    }
}
