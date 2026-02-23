using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Dialogues
{
	public partial class ExceptionDialouge : Window
	{
		private string exceptionText;
		private string messageText;
		private Action callback;
		[Export] private RichTextLabel exceptionLabel;
		[Export] private RichTextLabel messageLabel;
		[Export] private Button closeButton;
		[Export] private Button copyButton;
		public override void _Ready()
		{
			exceptionLabel = exceptionLabel ?? throw new MissingNodeReferenceException("exceptionLabel");
			messageLabel = messageLabel ?? throw new MissingNodeReferenceException("messageLabel");
			closeButton = closeButton ?? throw new MissingNodeReferenceException("close button");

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
		}
		public static ExceptionDialouge Instance(string message, Exception ex)
		{

			var exceptionDialouge = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/ExceptionDialogue.tscn").Instantiate<ExceptionDialouge>();
			exceptionDialouge.exceptionText = ex.ToString();
			exceptionDialouge.messageText = message;
			var tree = Engine.GetMainLoop() as SceneTree;
			tree.Root.AddChild(exceptionDialouge);
			return exceptionDialouge;
		}
	}
}
