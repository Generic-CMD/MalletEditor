using System;
using Godot;

namespace Mallet.src.Classes.Dialogues
{
	public partial class ColorPickerDialog : Window
	{
		private ColorPickerDialog() { }
		[Export]
		private ColorPicker ColorPicker;
		[Export]
		private SpinBox IntensityBox;
		private Color StartingColor;
		private Action<Color> Callback;
		public override void _Ready()
		{
			ColorPicker = ColorPicker ?? throw new MissingNodeReferenceException("Color Picker");
			IntensityBox = IntensityBox ?? throw new MissingNodeReferenceException("Intensity Box");

			float intensity = Mathf.Max(1f, Mathf.Max(StartingColor.R, Mathf.Max(StartingColor.G, StartingColor.B)));
			ColorPicker.Color = new Color(
				StartingColor.R / intensity,
				StartingColor.G / intensity,
				StartingColor.B / intensity,
				StartingColor.A
			);
			IntensityBox.MinValue = 1;
			IntensityBox.Step = 0.1;
			IntensityBox.AllowGreater = true;
			IntensityBox.Value = intensity;

			CloseRequested += CloseRequestedHandler;
			ColorPicker.ColorChanged += OnColorChanged;
			IntensityBox.ValueChanged += OnIntensityChanged;
		}
		private Color GetCombinedColor()
		{
			var c = ColorPicker.Color;
			float i = (float)IntensityBox.Value;
			return new Color(c.R * i, c.G * i, c.B * i, c.A);
		}
		private void OnColorChanged(Color color)
		{
			Callback?.Invoke(GetCombinedColor());
		}
		private void OnIntensityChanged(double value)
		{
			Callback?.Invoke(GetCombinedColor());
		}
		private void CloseRequestedHandler()
		{
			Callback?.Invoke(GetCombinedColor());
			Hide();
			QueueFree();
		}
		public override void _ExitTree()
		{
			CloseRequested -= CloseRequestedHandler;
			if (ColorPicker != null) ColorPicker.ColorChanged -= OnColorChanged;
			if (IntensityBox != null) IntensityBox.ValueChanged -= OnIntensityChanged;
		}
		public static void Instance(Action<Color> callback, Color startingColor)
		{
			var colorPicker = ResourceLoader.Load<PackedScene>("res://src/GodotScenes/ColorPickerWindow.tscn").Instantiate<ColorPickerDialog>();
			colorPicker.Callback = callback;
			colorPicker.StartingColor = startingColor;
			var tree = Engine.GetMainLoop() as SceneTree;
			tree.Root.AddChild(colorPicker);
		}
	}
}