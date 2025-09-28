using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
	[GlobalClass]
	public partial class ColorPickerWindow : Window
	{
		private ColorPicker ColorPicker;
		public Color StartingColor { get; set; }
		public Action<Color> Callback { get; set; }
		public override void _Ready()
		{
			ColorPicker = GetChild<ColorPicker>(0);
			ColorPicker.Color = StartingColor;
            CloseRequested += CloseRequestedHandler;
        }
        private void CloseRequestedHandler()
		{
			Callback(ColorPicker.Color);
			Hide();
			QueueFree();
		}
        public override void _ExitTree()
        {
			CloseRequested -= CloseRequestedHandler;
        }
    }
}
