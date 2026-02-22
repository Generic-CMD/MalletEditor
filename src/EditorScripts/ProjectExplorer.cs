using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Enum;
using Mallet.src.Singletons;
using Mallet.src.Static;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public partial class ProjectExplorer : VBoxContainer
{




	[Export] private HFlowContainer FileBoxContainer;

	[Export] private RichTextLabel DirectoryLabel;
	private string ModDirectory;
	private string[] projectFolders;
	private string[] projectFiles;
	[Export] MalletEditorServiceProvider EditorServiceProvider;
	[Export] private TextureButton BackButton;
	[Export] private Button AddButton;

	private List<string> selectedFiles = new List<string>();

	private string modRelativePath;


	private string projectRoot;

	private PackedScene nodePreload = GD.Load<PackedScene>("res://src/GodotScenes/explorernode.tscn");

	private FileSystemWatcher projectMonitor;

	public override void _Ready()
	{
		ModDirectory = Path.Combine(EditorPreferences.StormworksAppDataDirectory,"data","mods",EditorState.ActiveProjectName);
		projectRoot = $"{EditorPreferences.StormworksAppDataDirectory}/data/mods/{EditorState.ActiveProjectName}";
		projectFolders = Directory.GetDirectories(projectRoot);
		projectFiles = Directory.GetFiles(projectRoot);

		projectMonitor = new FileSystemWatcher(projectRoot);
		projectMonitor.Changed += MainDirectoryChanged;
		projectMonitor.Created += MainDirectoryChanged;
		projectMonitor.Deleted += MainDirectoryChanged;
		projectMonitor.Renamed += MainDirectoryChanged;
		projectMonitor.EnableRaisingEvents = true;

		PopulateExplorerNodes(projectRoot);
		modRelativePath = $"mods/{EditorState.ActiveProjectName}";
		UpdatePathHeader();

		BackButton.Pressed += SubDirectoryExited;

		AddButton.Pressed += AddObjectFromExplorer;
	}

	private void AddObjectFromExplorer()
	{
		foreach (string file in selectedFiles)
		{
			var extension = file.GetExtension();
			AddType selectedType;
			if (extension == "mesh")
			{
				selectedType = AddType.Mesh;
			}
			else if (extension != "phys")
			{
				selectedType = AddType.PhysicsMesh;
			}
			else
			{
				continue;
			}
			GD.Print(file);
			EditorServiceProvider.SpawnObjectInActiveTile(selectedType,ProjectResourceResolver.ResolveGlobalPath(file));
		}
	
	}

	private void MainDirectoryChanged(object sender, FileSystemEventArgs e)
	{
		CallDeferred(nameof(PopulateExplorerNodes), projectRoot);
	}
	private void UpdatePathHeader()
	{
		var truncatedPath = Path.GetFullPath(projectRoot).Split(@"\mods\");
		DirectoryLabel.Text = truncatedPath[1];
	}
	private void NodeClicked(ExplorerNode node)
	{
		if (node.NodeType == ExplorerNode.ExplorerType.Folder)
		{
			SubDirectoryEntered(node);
		}
		else if (node.NodeType == ExplorerNode.ExplorerType.File)
		{
			if (node.button.ButtonPressed)
			{
				selectedFiles.Add(node.filePath);
			}
			else
			{
				selectedFiles.Remove(node.filePath);
			}
		}
	}
	private void SubDirectoryEntered(ExplorerNode node)
	{
		modRelativePath = modRelativePath.PathJoin(node.Name);
		DirectoryLabel.Text = modRelativePath;
		projectRoot = projectRoot.PathJoin(node.Name);
		ClearNodes();
		PopulateExplorerNodes(projectRoot);
		projectMonitor.Path = projectRoot;
		UpdatePathHeader();
	}
	private void SubDirectoryExited()
	{
		if (Path.GetFullPath(projectRoot) == Path.GetFullPath(@$"{EditorPreferences.StormworksAppDataDirectory}/data/mods/{EditorState.ActiveProjectName}")) return;
		GD.Print(projectRoot);
		projectRoot = Directory.GetParent(projectRoot).ToString();
		ClearNodes();
		PopulateExplorerNodes(projectRoot);
		projectMonitor.Path = projectRoot;
		UpdatePathHeader();
	}

	private void PopulateExplorerNodes(string directory)
	{
		GD.Print("Finding new folders");
		projectFolders = Directory.GetDirectories(directory);
		projectFiles = Directory.GetFiles(directory);
		ClearNodes();
		foreach (string folder in projectFolders)
		{
			var node = nodePreload.Instantiate();
			var explorerNode = node as ExplorerNode;
			explorerNode.Name = folder.GetFile();
			explorerNode.InstantiateNode(ExplorerNode.ExplorerType.Folder, folder.GetFile());
			FileBoxContainer.AddChild(node);
			explorerNode.ExplorerNodeClicked += SubDirectoryEntered;
		} 
		
		foreach (string file in projectFiles)
		{

			var node = nodePreload.Instantiate();
			var explorerNode = node as ExplorerNode;
			explorerNode.Name = file.GetFile();
			explorerNode.filePath = file;
			GD.Print(file);
			explorerNode.InstantiateNode(ExplorerNode.ExplorerType.File, file.GetFile());
			FileBoxContainer.AddChild(node);
			explorerNode.ExplorerNodeClicked += NodeClicked;
		}

	}
	private void ClearNodes()
	{
		foreach (var child in FileBoxContainer.GetChildren())
		{
			FileBoxContainer.RemoveChild(child);
			child.QueueFree();
		}
	}
}

