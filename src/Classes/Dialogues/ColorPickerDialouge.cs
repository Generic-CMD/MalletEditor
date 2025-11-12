using Godot;
using System;

namespace Mallet.src.Classes.Dialogues
{
	public partial class ColorPickerDialouge : Window
    {
		private ColorPickerDialouge() { }
		[Export]
        private ColorPicker ColorPicker;
		private Color StartingColor;
		private Action<Color> Callback;
        public override void _Ready()
        {
            ColorPicker = ColorPicker ?? throw new MissingNodeReferenceException("Color Picker");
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
		public static void Instance(Action<Color> callback, Color startingColor)
		{
			var colorPicker = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/ColorPickerWindow.tscn").Instantiate<ColorPickerDialouge>();
			var tree = Engine.GetMainLoop() as SceneTree;
			tree.Root.AddChild(colorPicker);
			colorPicker.Callback = callback;
			colorPicker.StartingColor = startingColor;
		}
	}
}
