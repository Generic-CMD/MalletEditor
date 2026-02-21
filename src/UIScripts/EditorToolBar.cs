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
    [Export] private Button move;
	[Export] private Button rotate;
	[Export] private Button scale;
	[Export] private Button raycast;
	[Export] private Button pen;
	[Export] private Button tree;
	[Export] private Button array;
	[Export] private Gizmo3D gizmo;

	[Export] private TreeBrush TreeTool;
	[Export] private ArrayTool ArrayT;
	[Export] private Button track;

	public Node3D CurrentTool;


    //private Button CurrentlySelectedButton; 
    public override void _Ready()
    {
		move.Pressed += ToolChanged;
		rotate.Pressed += ToolChanged;
		scale.Pressed += ToolChanged;
		pen.Pressed += ToolChanged;
		tree.Pressed += ToolChanged;
		array.Pressed += ToolChanged;
		raycast.Pressed += ToolChanged;


		move.Pressed += MoveSelected;
        rotate.Pressed += RotateSelected;
        scale.Pressed += ScaleSelected;
		raycast.Pressed += RaycastSelected;
        pen.Pressed += PenSelected;
        tree.Pressed += TreeSelected;
        array.Pressed += ArraySelected;

		ProjectState.ArtificalSceneChanged +=  DisableEditorTools;

        gizmo.Mode = Gizmo3D.ToolMode.Move;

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
        OldTool?.DeselectTool();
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
	private void RaycastSelected()
	{
		gizmo.Mode = (ToolMode)Gizmo3D.TransformMode.None; // im not entirely sure why this works, but intellisence insisted on a cast, and it works so..
		EditorState.ActiveTool = Mallet.src.Enum.ToolType.Raycast;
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
        TreeTool.SelectTool();
    }

    private void ArraySelected()
    {
		if (EditorState.ActiveTool == Mallet.src.Enum.ToolType.Array) return;
		CurrentTool = ArrayT;
		EditorState.ActiveTool = Mallet.src.Enum.ToolType.Array;
		ArrayT.SelectTool();	

	}
}
