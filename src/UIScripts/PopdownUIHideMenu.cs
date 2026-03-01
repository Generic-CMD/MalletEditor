using Godot;
using System;

public partial class PopdownUIHideMenu : PopupMenu
{
	[Export] Control Right;
	[Export] Control Explorer;
	[Export] Control Asset;
	[Export] Control Property;
	private enum DropdownOptions
	{
		RightMenu,
		ProjectExplorer,
		AssetManager,
		PropertyMenu,
	}

	public override void _Ready()
	{
		IdPressed += ItemPressed;
	}

	private void ItemPressed(long id)
	{
		var currentState = IsItemChecked((int)id);
		var newState = !currentState;
		SetItemChecked((int)id, !currentState);
		switch ((DropdownOptions)id)
		{
			case DropdownOptions.RightMenu: Right.Visible = newState; break;
			case DropdownOptions.ProjectExplorer: Explorer.Visible = newState; break;
			case DropdownOptions.AssetManager: Asset.Visible = newState; break;
			case DropdownOptions.PropertyMenu: Property.Visible = newState; break;

		}
	}
}
