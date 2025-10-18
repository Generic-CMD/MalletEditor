using Godot;
using System;

namespace Mallet.src.Classes.Dialogues
{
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
    public static class ColorPickerDialouge
    {
        public static void Instance(Action<Color> callback, Color startingColor)
        {
            var colorPicker = (ColorPickerWindow)ResourceLoader.Load<PackedScene>("res://src/GodotScenes/ColorPickerWindow.tscn").Instantiate();
            colorPicker.Callback = callback;
            colorPicker.StartingColor = startingColor;
        }
    }
}
