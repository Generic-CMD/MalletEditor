using System;
using Godot;

namespace Mallet.src.Classes.Dialogues
{
	public partial class ExceptionDialog : Window
	{
		private string exceptionText;
		private string messageText;
		[Export] private RichTextLabel exceptionLabel;
		[Export] private RichTextLabel messageLabel;
		[Export] private Button closeButton;
		[Export] private Button copyButton;
		[Export] private AnimatedSprite2D animation;
		public override void _Ready()
		{
			exceptionLabel = exceptionLabel ?? throw new MissingNodeReferenceException("exceptionLabel");
			messageLabel = messageLabel ?? throw new MissingNodeReferenceException("messageLabel");
			closeButton = closeButton ?? throw new MissingNodeReferenceException("closeButton");
			animation = animation ?? throw new MissingNodeReferenceException("animation");

			animation.Play();

			exceptionLabel.Text = exceptionText;
			messageLabel.Text = messageText;

			copyButton.Pressed += () =>
			{
				DisplayServer.ClipboardSet($"Exception Label: {messageLabel.Text}, C# Exception: {exceptionLabel.Text}");
			};

			CloseRequested += () =>
			{
				QueueFree();
			};

			closeButton.Pressed += () =>
			{
				QueueFree();
			};

			FocusEntered += () =>
			{
				animation.Play();
			};
		}
		public static ExceptionDialog Instance(string message, Exception ex)
		{

			var ExceptionDialog = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/Dialogs/ExceptionDialog.tscn").Instantiate<ExceptionDialog>();
			ExceptionDialog.exceptionText = ex.ToString();
			ExceptionDialog.messageText = message;
			var tree = Engine.GetMainLoop() as SceneTree;
			tree.Root.AddChild(ExceptionDialog);
			return ExceptionDialog;
		}
	}
}
