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


	public event Action<ExplorerNode> ExplorerNodeClicked;
	public enum ExplorerType //TODO: maybe expand to mesh, etc
	{
		Folder,
		File
	}
	public ExplorerType NodeType;
	public override void _Ready()
	{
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

	}

}
