using Godot;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using System;

public partial class Testscene : Node3D
{
	public override void _Ready()
	{
		PropertyMenu propertyMenu = new PropertyMenu();
		StormworksMesh stormworksMesh = new StormworksMesh();
		stormworksMesh.LoadMesh("C:/Users/Generic/Documents/tellemtobringoutthewholebevy/arctic_island_playerbase.mesh");
		AddChild(stormworksMesh);
		var controlRoot = GetNode<Control>("Control");
		controlRoot.AddChild(propertyMenu);
		propertyMenu.SetSelected(stormworksMesh);
	}
}
