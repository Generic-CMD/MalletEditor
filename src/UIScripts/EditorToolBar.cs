using System;
using Gizmo3DPlugin;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.Editor;
using Mallet.src.Singletons;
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

        move.Pressed += ToolChanged;
        rotate.Pressed += ToolChanged;
        scale.Pressed += ToolChanged;
        pen.Pressed += ToolChanged;
        tree.Pressed += ToolChanged;
        array.Pressed += ToolChanged;

        move.Pressed += MoveSelected;
        rotate.Pressed += RotateSelected;
        scale.Pressed += ScaleSelected;
        pen.Pressed += PenSelected;
        tree.Pressed += TreeSelected;
        array.Pressed += ArraySelected;

        ProjectState.ArtificalSceneChanged +=  DisableEditorTools;

        gizmo.Mode = Gizmo3D.ToolMode.Move;

        ToolNode = GetNode<Node3D>("/root/Root/Tools/");
        TreeTool = ToolNode.GetNode<TreeBrush>("TreeBrush");
    }

    private void DisableEditorTools(Node3D node)
    {
        if (node is EditorRoot)
        {
            pen.Disabled = false;
            tree.Disabled = false;  
        }
        else if (node is AssetEditorRoot)
        {
            pen.Disabled = true;
            tree.Disabled = true;
        }
    }

    private void ToolChanged()
    {
        if (CurrentTool == null)
        {
            return;
        }
        var OldTool = CurrentTool as IEditorTool;
        OldTool?.CloseToolMenu();
    }
    private void MoveSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Move;
        EditorState.ActiveTool = Mallet.src.Enum.ToolType.Transform;
    }

    private void RotateSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Rotate;
        EditorState.ActiveTool = Mallet.src.Enum.ToolType.Transform;
    }

    private void ScaleSelected()
    {
        gizmo.Mode = Gizmo3D.ToolMode.Scale;
        EditorState.ActiveTool = Mallet.src.Enum.ToolType.Transform;
    }

    private void PenSelected()
    {
        EditorState.ActiveTool = Mallet.src.Enum.ToolType.Pen;
    }

    private void TreeSelected()
    {
        if (EditorState.ActiveTool == Mallet.src.Enum.ToolType.Tree)
        {
            return;
        }

        CurrentTool = TreeTool;
        EditorState.ActiveTool = Mallet.src.Enum.ToolType.Tree;
        TreeTool.ToolActive();
        TreeTool.CreateBrushArea();
    }

    private void ArraySelected()
    {
        EditorState.ActiveTool = Mallet.src.Enum.ToolType.Array;
    }
}
