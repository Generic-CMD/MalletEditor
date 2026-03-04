using System;
using Godot;

namespace Mallet.src.Classes.Dialogs
{
	public partial class UserFieldDialog : Window
	{
		private string messageText;
		[Export] private RichTextLabel messageLabel;
		[Export] private LineEdit UserEdit;
		[Export] private Button okButton;
		[Export] private Button cancelButton;
		public override void _Ready()
		{
			messageLabel.Text = messageText;

			CloseRequested += () =>
			{
				QueueFree();
			};

			okButton.Pressed += () =>
			{
				QueueFree();
			};
		}
		public static UserFieldDialog Instance(string message, Action<string> onConfirm)
		{

			var dialog = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/Dialogs/UserFieldDialog.tscn").Instantiate<UserFieldDialog>();
			dialog.messageText = message;
			var tree = Engine.GetMainLoop() as SceneTree;
			tree.Root.AddChild(dialog);
			dialog.okButton.Pressed += () => onConfirm(dialog.UserEdit.Text);
			return dialog;
		}
	}
}
