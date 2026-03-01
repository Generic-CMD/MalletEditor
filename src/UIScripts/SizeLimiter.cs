using Godot;
using System;

public partial class SizeLimiter : HSplitContainer
{
	[Export] float MaximumSize;
	[Export] float MinimumSize;

	public override void _Ready()
	{
		Dragged += OnDragged;
	}

	private void OnDragged(long offset)
	{
		float half = Size.X / 2f;
		float leftSize = half + offset;
		float clamped = Mathf.Clamp(leftSize, MinimumSize, MaximumSize);
		SplitOffsets[0] = (int)(clamped - half);
	}
}