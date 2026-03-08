using Godot;
using Mallet.src.Classes.Resources;

public partial class ExceptionDialogDetailsButton : Button
{
	[Export] private Control details;
	[Export] private Window parent;
	public override void _Ready()
	{
		var upIcon = GodotResourceServer.Get<Texture2D>("res://icons/arrowr_icon.svg");
		var downIcon = GodotResourceServer.Get<Texture2D>("res://icons/arrowd_icon.svg");
		Toggled += (bool state) =>
		{
			Icon = state == false ? upIcon : downIcon;
			details.Visible = state;
			parent.Size = state != false ? new Vector2I(500, 400) : new Vector2I(500, 200);
		};
	}
}
