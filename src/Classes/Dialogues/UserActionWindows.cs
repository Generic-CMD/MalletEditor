using System.Drawing;
using Godot;
using static Godot.Window;

namespace Mallet.src.Classes.Dialogues
{
	partial class UserActionWindows
	{
		internal partial class ConfirmationWindow : ConfirmationDialog
		{
			internal ConfirmationWindow(string Message)
			{
				DialogText = Message;
				Size = new Vector2I(520, 100);
				InitialPosition = WindowInitialPosition.CenterMainWindowScreen;
				Transient = true;
				Exclusive = true;
				Visible = true;
			}
		}
		internal partial class AcceptWindow : AcceptDialog
		{
			internal AcceptWindow(string Message)
			{
				DialogText = Message;
				Size = new Vector2I(520, 100);
				InitialPosition = WindowInitialPosition.CenterMainWindowScreen;
				Transient = true;
				Exclusive = true;
				Visible = true;
			}
		}
	}
}
