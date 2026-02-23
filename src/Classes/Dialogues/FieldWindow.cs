using System;
using Godot;

public partial class FieldWindow : Window
{
	[Export] public Label Label;
	[Export] public LineEdit UserContent;
	[Export] public Button UserSubmitButton;

	public event Action<string> UserInputSubmitted;
	public override void _Ready()
	{
		Transient = true;
		Exclusive = true;
		UserSubmitButton.Pressed += UserSubmit;
		CloseRequested += () => QueueFree();
	}

	private void UserSubmit()
	{
		if (UserContent.Text == string.Empty) return;
		UserInputSubmitted.Invoke(UserContent.Text);
	}
}
