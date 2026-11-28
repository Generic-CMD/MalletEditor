using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Godot;
using Mallet.GodotScenes.ToolWindows;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;

namespace Mallet.src.Classes.Editor;

[GlobalClass]
public  partial class TrainImportTool : Node3D, IEditorTool
{
	[Export] private TrainConfig config;
	[Export] private MalletEditorServiceProvider serviceProvider;
	public void SelectTool()
	{
		Active = true;
		FetchToolWindow();
	}
	

	public void DeselectTool()
	{
		Active = false;
		CloseToolWindow();
		config.Import.Pressed -= UseTool;
		config.FileButton.Pressed -= SelectorDialog;
	}

	public void FetchToolWindow()
	{
		config.Import.Pressed += UseTool;
		config.FileButton.Pressed += SelectorDialog;
		config.Visible = true;
	}

	private void SelectorDialog()
	{
		var dialog = new FileDialog();
		dialog.UseNativeDialog = true;
		dialog.FileMode = FileDialog.FileModeEnum.OpenFile;
		dialog.Filters = ["*.obj"];
		dialog.FileSelected += (string file) =>
		{
			config.Path.Text = file;
			RemoveChild(dialog);
			dialog.QueueFree();
		};
		dialog.Visible = true;
		AddChild((dialog));
	}

	public void CloseToolWindow()
	{
		config.Import.Pressed -= UseTool;
		config.Visible = false;
	}

	public void UseTool()
	{
		try
		{
			var path = config.Path.Text;
			var nodes = GetNodePositions(path);
			var connections = GetNodeConnections(path);
			var createdNodes = new List<StormworksTrain>();
			foreach (Vector3 position in nodes)
			{
				var vertice = nodes.IndexOf(position);
				var node = (StormworksTrain) serviceProvider.SpawnObjectInActiveTile(AddType.TrainTracks);
				node.Name = $"mtrain_{node.Name}";
				node.Id = node.Name;
				createdNodes.Add(node);
				node.Position = position;
			}
			foreach (StormworksTrain node in createdNodes)
			{
				var vertice = createdNodes.IndexOf(node);
				var links = connections.Where(e => e.Item1 == vertice || e.Item2 == vertice).Select(e => e.Item1 == vertice ? e.Item2 : e.Item1);
				foreach (var link in links)
				{
					node.Links.Add(createdNodes[link].Id);
					node.LinkAmount += 1;
				}
			}

		}
		catch (Exception ex)
		{
			ExceptionDialog.Instance("Failed to import tracks!", ex);
		}
	}
	
	public List<Vector3> GetNodePositions(string path)
	{
		var verts = new List<Vector3>();
		foreach (var line in File.ReadLines(path))
		{
			var p = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			if (p.Length >= 4 && p[0] == "v")
			{
				verts.Add(new Vector3(
					float.Parse(p[1], CultureInfo.InvariantCulture),
					float.Parse(p[2], CultureInfo.InvariantCulture),
					float.Parse(p[3], CultureInfo.InvariantCulture)));
			}
		}
		return verts;
	}
	public List<(int, int)> GetNodeConnections(string path)
	{
		var edges = new List<(int, int)>();
		int vertCount = 0; // needed for negative indices

		int Idx(string s)
		{
			int i = int.Parse(s.Split('/')[0]);
			return i > 0 ? i - 1 : vertCount + i;
		}

		foreach (var line in File.ReadLines(path))
		{
			var p = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			if (p.Length == 0) continue;

			if (p[0] == "v") vertCount++;
			else if (p[0] == "l")
			{
				for (int i = 1; i < p.Length - 1; i++)
					edges.Add((Idx(p[i]), Idx(p[i + 1])));
			}
		}
		return edges;
	}
	public bool Active { get; set; }
	public PanelContainer ToolWindow { get; set; }
}