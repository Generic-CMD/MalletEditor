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
	[Export] private Button tree;
	[Export] private Button Mineral;
	[Export] private Button array;
	[Export] private Button train;
	[Export] private Gizmo3D gizmo;

	[Export] private TreeBrush TreeTool;
	[Export] private ArrayTool ArrayT;
	[Export] private MineralBrush MineralTool;
	[Export] private TrainImportTool TrainImport;
	[Export] private Button track;

	public Node3D CurrentTool;


	//private Button CurrentlySelectedButton; 
	public override void _Ready()
	{
		move.Pressed += ToolChanged;
		rotate.Pressed += ToolChanged;
		scale.Pressed += ToolChanged;
		tree.Pressed += ToolChanged;
		Mineral.Pressed += ToolChanged;
		array.Pressed += ToolChanged;
		raycast.Pressed += ToolChanged;
		train.Pressed += ToolChanged;

		move.Pressed += MoveSelected;
		rotate.Pressed += RotateSelected;
		scale.Pressed += ScaleSelected;
		raycast.Pressed += RaycastSelected;
		tree.Pressed += TreeSelected;
		Mineral.Pressed += MineralSelected;
		array.Pressed += ArraySelected;
		train.Pressed += TrainSelected;
		ProjectState.ArtificalSceneChanged += DisableEditorTools;

		gizmo.Mode = Gizmo3D.ToolMode.Move;

	}



	public override void _ExitTree()
	{
		move.Pressed -= ToolChanged;
		rotate.Pressed -= ToolChanged;
		scale.Pressed -= ToolChanged;
		tree.Pressed -= ToolChanged;
		Mineral.Pressed -= ToolChanged;
		array.Pressed -= ToolChanged;
		raycast.Pressed -= ToolChanged;
		train.Pressed -= ToolChanged;


		move.Pressed -= MoveSelected;
		rotate.Pressed -= RotateSelected;
		scale.Pressed -= ScaleSelected;
		raycast.Pressed -= RaycastSelected;
		tree.Pressed -= TreeSelected;
		Mineral.Pressed -= MineralSelected;
		array.Pressed -= ArraySelected;
		train.Pressed -= TrainSelected;
		ProjectState.ArtificalSceneChanged -= DisableEditorTools;
	}

	private void DisableEditorTools(Node3D node)
	{
		if (node is EditorRoot)
		{
			tree.Disabled = false;
		}
		else if (node is AssetEditorRoot)
		{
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
	private void TrainSelected()
	{
		if (EditorState.ActiveTool == Mallet.src.Enum.ToolType.Track)
		{
			return;
		}

		CurrentTool = TrainImport;
		EditorState.ActiveTool = Mallet.src.Enum.ToolType.Track;
		TrainImport.SelectTool();
	}
	private void MineralSelected()
	{
		if (EditorState.ActiveTool == Mallet.src.Enum.ToolType.Mineral)
		{
			return;
		}

		CurrentTool = MineralTool;
		EditorState.ActiveTool = Mallet.src.Enum.ToolType.Mineral;
		MineralTool.SelectTool();
	}


	private void ArraySelected()
	{
		if (EditorState.ActiveTool == Mallet.src.Enum.ToolType.Array) return;
		CurrentTool = ArrayT;
		EditorState.ActiveTool = Mallet.src.Enum.ToolType.Array;
		ArrayT.SelectTool();

	}
}
