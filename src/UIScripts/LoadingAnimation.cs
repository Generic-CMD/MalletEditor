using Godot;

public partial class LoadingAnimation : AnimatedSprite2D
{
	public override void _Ready()
	{
		Play("default");
	}
}
