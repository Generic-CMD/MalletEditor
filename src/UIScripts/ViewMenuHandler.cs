
using System;
using Godot;

public partial class ViewMenuHandler : PopupMenu
{
	private string[] ObjectGroups =
	{
		"meshes",
		"physics_meshes",
		"lights_omni",
		"lights_spot",
		"lights_tube",
		"screens",
		"edit_areas",
		"interactables",
		"door_logic_nodes",
		"light_logic_nodes",
		"rotation_logic_nodes",
		"hanger_door_logic_nodes",
		"audio_logic_nodes",
		"tile_markers",
		"mission_zones",
		"dynamic_markers",
		"ladders",
		"perches",
		"fires",
		"train_tracks",
		"volcano_markers",
		"mineral_rocks",
		"trees",
		"Christmas",
		"Halloween"
	};

	private string[] ObjectGroupNames =
	{
		"Meshes",
		"Physics Meshes",
		"Omni Lights",
		"Spot Lights",
		"Tube Lights",
		"Screens",
		"Edit Areas",
		"Interactables",
		"Door Logic Nodes",
		"Light Logic Nodes",
		"Rotation Logic Nodes",
		"Hanger Door Logic Nodes",
		"Audio Logic Nodes",
		"Tile Markers",
		"Mission Zones",
		"Dynamic Markers",
		"Ladders",
		"Perches",
		"Fires",
		"Train Tracks",
		"Volcano Markers",
		"Mineral Rocks",
		"Trees",
		"Christmas Objects",
		"Halloween Objects"
	};
	private bool[] States;
	public override void _Ready()
	{
		Array.Resize(ref States, ObjectGroupNames.Length);
		for (int i = 0; i < ObjectGroups.Length; i++)
		{
			string name = ObjectGroupNames[i];
			AddCheckItem(name);
			if (i == 1 || i > 22)
			{
				//Physics or seasonal flags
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
		if (group == "meshes")
		{
			GetTree().CallGroup(group, MethodName.Set, "transparency", nowState ? 0f : 1.0f);
		}
		else
		{
			GetTree().CallGroup(group, MethodName.SetVisible, nowState);
		}
		States[id] = nowState;
	}
}