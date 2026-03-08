using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Godot;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.Resources;
using Mallet.src.Enum;
using Mallet.src.Singletons;
using Mallet.src.Static;

public partial class ProjectExplorer : PanelContainer
{
	[Export] private HFlowContainer FileBoxContainer;
	[Export] private Label DirectoryLabel;
	[Export] private MalletEditorServiceProvider EditorServiceProvider;
	[Export] private TextureButton BackButton;
	[Export] private Button AddButton;
	[Export] private Button ProjectModButton;
	[Export] private Button StormworksGameButton;
	[Export] private Label SelectedFilesLabel;
	[Export] private LineEdit SearchLineEdit;
	[Export] private OptionButton FileTypeFilter;

	private enum FileTypeFilterMode
	{
		All = 0,
		Mesh = 1,
		Phys = 2
	}

	private string modRootDirectory;
	private string gameRootDirectory;
	private string activeRootDirectory;

	private string projectRoot;
	private string modRelativePath;

	private List<string> selectedFiles = new List<string>();

	private PackedScene nodePreload = GodotResourceServer.Get<PackedScene>("res://src/GodotScenes/explorernode.tscn");
	private FileSystemWatcher projectMonitor;

	private int scanGeneration = 0;

	public override void _Ready()
	{
		modRootDirectory = Path.Combine(EditorPreferences.StormworksAppDataDirectory, "data", "mods", EditorState.ActiveProjectName);
		gameRootDirectory = Path.Combine(EditorPreferences.StormworksSteamDirectory, "rom");

		SwitchToDirectory(modRootDirectory);

		projectMonitor = new FileSystemWatcher(projectRoot);
		projectMonitor.Changed += MainDirectoryChanged;
		projectMonitor.Created += MainDirectoryChanged;
		projectMonitor.Deleted += MainDirectoryChanged;
		projectMonitor.Renamed += MainDirectoryChanged;
		projectMonitor.EnableRaisingEvents = true;

		BackButton.Pressed += SubDirectoryExited;
		AddButton.Pressed += AddSelectedObjects;

		ProjectModButton.Pressed += () => SwitchToDirectory(modRootDirectory);
		StormworksGameButton.Pressed += () => SwitchToDirectory(gameRootDirectory);

		SearchLineEdit.TextChanged += _ => ApplyFilter();
		FileTypeFilter.ItemSelected += _ => ApplyFilter();
	}

	private void SwitchToDirectory(string rootDirectory)
	{
		activeRootDirectory = rootDirectory;
		projectRoot = rootDirectory;
		ClearSelection();

		if (projectMonitor != null)
			projectMonitor.Path = projectRoot;

		modRelativePath = rootDirectory == modRootDirectory
			? $"mods/{EditorState.ActiveProjectName}"
			: "rom";

		UpdatePathHeader();
		UpdateSelectedLabel();
		PopulateExplorerNodes(projectRoot);
	}

	public void AddSelectedFile(string file)
	{
		try
		{
			var extension = file.GetExtension();
			AddType selectedType;
			if (extension == "mesh")
			{
				selectedType = AddType.Mesh;
			}
			else if (extension == "phys")
			{
				selectedType = AddType.PhysicsMesh;
			}
			else
			{
				throw new InvalidDataException("Object is not of type mesh or phys");
			}
			EditorServiceProvider.SpawnObjectInActiveTile(selectedType, ProjectResourceResolver.ResolveGlobalPath(file));
		}
		catch (Exception ex)
		{
			GD.Print("caught exception");
			ExceptionDialog.Instance("Failed to add object to scene!", ex);
		}
	}

	private void AddSelectedObjects()
	{
		foreach (string file in selectedFiles)
		{
			AddSelectedFile(file);
		}
	}

	private void MainDirectoryChanged(object sender, FileSystemEventArgs e)
	{
		CallDeferred(nameof(PopulateExplorerNodes), projectRoot);
	}

	private void UpdatePathHeader()
	{
		var truncatedPath = Path.GetFullPath(projectRoot).Split(@"\data\");
		DirectoryLabel.Text = truncatedPath.Length > 1 ? truncatedPath[1] : projectRoot;
	}

	private void UpdateSelectedLabel()
	{
		if (SelectedFilesLabel != null)
			SelectedFilesLabel.Text = $"{selectedFiles.Count} Files Selected";
	}

	private void ClearSelection()
	{
		selectedFiles.Clear();
		UpdateSelectedLabel();
	}

	private void ClearSearch()
	{
		if (SearchLineEdit != null)
			SearchLineEdit.Text = "";
	}

	private void ApplyFilter()
	{
		string query = SearchLineEdit?.Text ?? "";
		var filterMode = (FileTypeFilterMode)(FileTypeFilter?.Selected ?? 0);

		foreach (var child in FileBoxContainer.GetChildren())
		{
			if (child is not ExplorerNode node) continue;

			// Folders always pass the type filter, only check search
			if (node.NodeType == ExplorerNode.ExplorerType.Folder)
			{
				node.Visible = string.IsNullOrEmpty(query) ||
					node.Name.ToString().Contains(query, StringComparison.OrdinalIgnoreCase);
				continue;
			}

			// File type filter
			bool passesTypeFilter = filterMode switch
			{
				FileTypeFilterMode.Mesh => node.filePath.GetExtension() == "mesh",
				FileTypeFilterMode.Phys => node.filePath.GetExtension() == "phys",
				_ => true
			};

			// Search filter
			bool passesSearchFilter = string.IsNullOrEmpty(query) ||
				node.Name.ToString().Contains(query, StringComparison.OrdinalIgnoreCase);

			node.Visible = passesTypeFilter && passesSearchFilter;
		}
	}

	private void NodeClicked(ExplorerNode node)
	{
		if (node.NodeType == ExplorerNode.ExplorerType.File)
		{
			if (node.button.ButtonPressed)
			{
				if (!selectedFiles.Contains(node.filePath))
					selectedFiles.Add(node.filePath);
			}
			else
			{
				selectedFiles.Remove(node.filePath);
			}
			UpdateSelectedLabel();
		}
	}

	private void SubDirectoryEntered(ExplorerNode node)
	{
		projectRoot = projectRoot.PathJoin(node.Name);
		ClearSelection();
		ClearNodes();
		projectMonitor.Path = projectRoot;
		UpdatePathHeader();
		PopulateExplorerNodes(projectRoot);
	}

	private void SubDirectoryExited()
	{
		if (Path.GetFullPath(projectRoot) == Path.GetFullPath(activeRootDirectory)) return;

		projectRoot = Directory.GetParent(projectRoot).ToString();
		ClearSelection();
		ClearNodes();
		projectMonitor.Path = projectRoot;
		UpdatePathHeader();
		PopulateExplorerNodes(projectRoot);
	}

	private void PopulateExplorerNodes(string directory)
	{
		int generation = Interlocked.Increment(ref scanGeneration);

		ClearNodes();

		var thread = new Thread(() =>
		{
			string[] folders;
			string[] files;

			try
			{
				folders = Directory.GetDirectories(directory);
				files = Directory.GetFiles(directory);
			}
			catch (System.Exception e)
			{
				GD.PrintErr($"ProjectExplorer: failed to scan '{directory}': {e.Message}");
				return;
			}

			if (generation != scanGeneration) return;

			CallDeferred(nameof(BuildNodes), folders, files, generation);
		});

		thread.IsBackground = true;
		thread.Start();
	}

	private void BuildNodes(string[] folders, string[] files, int generation)
	{
		if (generation != scanGeneration) return;

		foreach (string folder in folders)
		{
			var node = nodePreload.Instantiate();
			var explorerNode = node as ExplorerNode;
			explorerNode.Name = folder.GetFile();
			explorerNode.InstantiateNode(ExplorerNode.ExplorerType.Folder, folder.GetFile());
			FileBoxContainer.AddChild(node);
			explorerNode.ExplorerNodeClicked += SubDirectoryEntered;
		}

		foreach (string file in files)
		{
			var node = nodePreload.Instantiate();
			var explorerNode = node as ExplorerNode;
			explorerNode.Name = file.GetFile();
			explorerNode.filePath = file;
			explorerNode.InstantiateNode(ExplorerNode.ExplorerType.File, file.GetFile());
			FileBoxContainer.AddChild(node);
			explorerNode.ExplorerNodeClicked += NodeClicked;
			explorerNode.ExplorerNodeRequestAdd += (ExplorerNode node) => AddSelectedFile(node.filePath);
		}

		ApplyFilter();
	}

	private void ClearNodes()
	{
		ClearSearch();
		foreach (var child in FileBoxContainer.GetChildren())
		{
			FileBoxContainer.RemoveChild(child);
			child.QueueFree();
		}
	}
}