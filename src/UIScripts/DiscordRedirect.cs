using Godot;
using System;
using System.Reflection.Metadata.Ecma335;


public partial class DiscordRedirect : Button
{
	public override void _Ready()
	{
		Pressed += () => OS.ShellOpen("https://discord.gg/rvcGcRMQdV");
	}
}
