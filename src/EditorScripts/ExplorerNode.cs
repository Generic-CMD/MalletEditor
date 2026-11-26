using System;
using Godot;

public partial class ExplorerNode : PanelContainer
{

	private Texture2D fileIcon;
	private Texture2D folderIcon;
	public string filePath;
	[Export] private TextureRect iconRect;
	[Export] private Label label;
	[Export] public Button button;
	[Export] public Label filetypeLabel;


	public event Action<ExplorerNode> ExplorerNodeClicked;
	public event Action<ExplorerNode> ExplorerNodeRequestAdd;
	public enum ExplorerType //TODO: maybe expand to mesh, etc
	{
		Folder,
		File
	}
	public ExplorerType NodeType;
	public override void _Ready()
	{
		button.GuiInput += (InputEvent e) =>
		{
			if (e is InputEventMouseButton mouse &&
				mouse.ButtonIndex == MouseButton.Left &&
				mouse.DoubleClick)
			{
				ExplorerNodeRequestAdd.Invoke(this);
			}
		};

		button.Pressed += () => ExplorerNodeClicked.Invoke(this);
	}
	public void InstantiateNode(ExplorerType type, string fileName)
	{
		fileIcon = GD.Load<Texture2D>("res://icons/explorerfile_icon.svg");
		folderIcon = GD.Load<Texture2D>("res://icons/folder_icon.svg");
		NodeType = type;
		if (type == ExplorerType.Folder)
		{
			iconRect.Texture = folderIcon;
		}
		else if (type == ExplorerType.File)
		{
			iconRect.Texture = fileIcon;
			button.ToggleMode = true;
		}
		label.Text = fileName;
		button.TooltipText = fileName;
		filetypeLabel.Text = fileName.GetExtension();
	}

}
