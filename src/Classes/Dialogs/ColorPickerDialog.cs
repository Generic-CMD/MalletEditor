using System;
using Godot;

namespace Mallet.src.Classes.Dialogues
{
	public partial class ColorPickerDialog : Window
	{
		private ColorPickerDialog() { }
		[Export]
		private ColorPicker ColorPicker;
		private Color StartingColor;
		private Action<Color> Callback;
		public override void _Ready()
		{
			ColorPicker = ColorPicker ?? throw new MissingNodeReferenceException("Color Picker");
			ColorPicker.Color = StartingColor;
			CloseRequested += CloseRequestedHandler;
			ColorPicker.ColorChanged += (Color color) => Callback(color);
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
			var colorPicker = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/ColorPickerWindow.tscn").Instantiate<ColorPickerDialog>();
			var tree = Engine.GetMainLoop() as SceneTree;
			tree.Root.AddChild(colorPicker);
			colorPicker.Callback = callback;
			var pickerObject = colorPicker.GetChild<ColorPicker>(0);
			pickerObject.Color = startingColor;
		}
	}
}
