using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Singletons;
using static Mallet.src.Classes.Editor.TreeBrush;

namespace Mallet.src.Classes.Editor
{
	[GlobalClass]
	public partial class ArrayTool : Node3D, IEditorTool
	{
		public bool Active { get; set; } = false;

		public int Count { get; private set; } = 1;
		public float OffsetX { get; private set; } = 1f;
		public float OffsetY { get; private set; } = 0f;
		public float OffsetZ { get; private set; } = 0f;

		public PanelContainer ToolWindow { get; set; }
		[Export] private PanelContainer RightScreen;


		public void FetchToolWindow()
		{
			var window = GD.Load<PackedScene>("res://src/GodotScenes/ToolWindows/Array.tscn").Instantiate();
			ToolWindow = window as PanelContainer;
			RightScreen.AddChild(ToolWindow);

			ArrayConfig config = window as ArrayConfig;

			config.Count.TextSubmitted += (string text) => Count = text.ToInt();
			config.OffsetX.TextSubmitted += (string text) => OffsetX = text.ToFloat();
			config.OffsetY.TextSubmitted += (string text) => OffsetY = text.ToFloat();
			config.OffsetZ.TextSubmitted += (string text) => OffsetZ = text.ToFloat();
			config.ArrayButton.Pressed += UseTool;
		}

		public void CloseToolWindow()
		{
			RightScreen.RemoveChild(ToolWindow);
			ToolWindow.QueueFree();
		}

		public void SelectTool()
		{
			Active = true;
			FetchToolWindow();
		}

		public void DeselectTool()
		{
			Active = false;
			CloseToolWindow();
		}

		public void UseTool()
		{
			CreateArray();
		}

		private void CreateArray()
		{
			if (EditorState.SelectedObjects.Count > 1)
			{
				var window = new UserActionWindows.AcceptWindow("You cannot array multiple objects at once!");
				return;
			}
			var selectedObject = EditorState.SelectedObjects[0];
			var parent = selectedObject.GetParent();
			GD.Print("Starting Array");
			for (int i = 1; i <= Count; i++)
			{
				Node3D newObject;
				GD.Print("Attempting to array");
				if (selectedObject is StormworksMesh mesh)
				{
					newObject = StormworksMesh.CreateFromMesh(mesh.RomPath);
					var newMesh = newObject as StormworksMesh;
					newMesh.BuildCollider();
					foreach (var group in mesh.GetGroups())
					{
						newObject.AddToGroup(group);
					}
				}
				else if (selectedObject is StormworksPhys phys)
				{
					newObject = StormworksPhys.LoadFromMesh(phys.RomPath);
					var newPhys = newObject as StormworksPhys;
					newPhys.BuildCollider();
					foreach (var group in phys.GetGroups())
					{
						newObject.AddToGroup(group);
					}
				}
				else
				{
					newObject = (Node3D)selectedObject.Duplicate();
				}
				newObject.Transform = selectedObject.Transform;
				parent.AddChild(newObject);
				newObject.Position += new Vector3(OffsetX*i, OffsetY*i, OffsetZ*i);
			}
		}
	}
}

