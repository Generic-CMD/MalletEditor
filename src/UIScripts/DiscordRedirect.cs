using Godot;


public partial class DiscordRedirect : Button
{
	public override void _Ready()
	{
		Pressed += () => OS.ShellOpen("https://discord.gg/rvcGcRMQdV");
	}
}
