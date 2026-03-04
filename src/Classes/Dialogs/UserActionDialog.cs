using System;
using Godot;

namespace Mallet.src.Classes.Dialogs
{
	public partial class UserActionDialog : Window
	{
		private string messageText;
		[Export] private RichTextLabel messageLabel;
		[Export] private Button okButton;
		[Export] private Button cancelButton;
		public override void _Ready()
		{
			messageLabel.Text = messageText;

			CloseRequested += () =>
			{
				QueueFree();
			};
			cancelButton.Pressed += () => QueueFree();
			okButton.Pressed += () =>
			{
				QueueFree();
			};
		}
		public static UserActionDialog Instance(string message, Action onConfirm)
		{

			var dialog = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/Dialogs/UserActionDialog.tscn").Instantiate<UserActionDialog>();
			dialog.messageText = message;
			var tree = Engine.GetMainLoop() as SceneTree;
			tree.Root.AddChild(dialog);
			dialog.okButton.Pressed += onConfirm;
			return dialog;
		}
	}
}
