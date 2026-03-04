using System;
using Godot;

namespace Mallet.src.Classes.Dialogs
{
	public partial class NotificationDialog : Window
	{
		private string messageText;
		[Export] private RichTextLabel messageLabel;
		[Export] private Button okButton;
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
		public static NotificationDialog Instance(string message)
		{

			var dialog = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/Dialogs/NotificationDialog.tscn").Instantiate<NotificationDialog>();
			dialog.messageText = message;
			var tree = Engine.GetMainLoop() as SceneTree;
			tree.Root.AddChild(dialog);
			return dialog;
		}
	}
}
