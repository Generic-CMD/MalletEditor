using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
	[GlobalClass]
	public partial class SelectColorDiag : Window
	{
		private ColorPicker ColorPicker;
		private Color StartingColor;
		private Action<Color> Callback { get; }
		public SelectColorDiag(Action<Color> callback, Color startingColor)
		{
			StartingColor = startingColor;
			Title = "Enter a Color";
			Size = new Vector2I(298,500);
			Unresizable = true;
			PopupWindow = true;
			Callback = callback;
		}
		public override void _Ready()
		{
			ColorPicker = new ColorPicker();
			ColorPicker.Color = StartingColor;
            AddChild(ColorPicker);
        }
        private void CloseRequestedHandler()
		{
			Callback(ColorPicker.Color);
			Free();
		}
        public override void _ExitTree()
        {
			CloseRequested -= CloseRequestedHandler;
        }
    }
}
