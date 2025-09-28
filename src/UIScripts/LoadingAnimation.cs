using Godot;
using System;

public partial class LoadingAnimation : AnimatedSprite2D
{
	public override void _Ready()
	{
		Play("default");
	}
}
