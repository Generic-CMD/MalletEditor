using Accessibility;
using Godot;
using System;

public partial class ViewMenuHandler : PopupMenu
{
	private string[] ObjectGroups =
	{
		"meshes",
        "physics_meshes",
		"lights_omni",
		"lights_spot",
		"lights_tube",
		"edit_areas",
		"interactables",
		"trees"
	};
	private string[] ObjectGroupNames =
	{
		"Meshes",
		"Physics",
		"Omni Lights",
		"Spot Lights",
		"Tube Lights",
		"Edit Areas",
		"Interactables",
		"Trees"
	};
	private bool[] States;
	public override void _Ready()
	{
		Array.Resize(ref States, ObjectGroupNames.Length);
		for (int i = 0; i < ObjectGroups.Length; i++)
		{
			string name = ObjectGroupNames[i];
			AddCheckItem(name);
			if (i == 1)
			{
				//Physics
				States[i] = false;
			}
			else
			{
				States[i] = true;
				SetItemChecked(i, true);
			}
		}
		IdPressed += TabPressed;
	}
	private void TabPressed(long id)
	{
		bool nowState = !States[id];
		SetItemChecked((int)id, nowState);
		GD.Print("View Tab Pressed with ID " + id);
		string group = ObjectGroups[id];
		GetTree().CallGroup(group, MethodName.SetVisible, nowState);
		States[id] = nowState;
	}
}