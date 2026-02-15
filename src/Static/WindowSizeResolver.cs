using System;
using System.Reflection;
using Godot;


namespace Mallet.src.Static
{
	public static class WindowSizeResolver
	{
		private enum WindowOptions
		{
			Windowed,
			Borderless,
			Fullscreen
		}
		public static void InterpretWindowMode(Window window, int index)
		{
			switch ((WindowOptions)index)
			{
				case WindowOptions.Windowed:
					ChangeToWindowed(window);
					break;
				case WindowOptions.Borderless:
					ChangeToWindowedBorderless(window);
					break;
				case WindowOptions.Fullscreen:
					ChangeToExclusiveFullscreen(window);
					break;
			}
		}
		public static void ChangeToWindowed(Window window)
		{
			var currentSize = window.Size;
			window.Size = new Vector2I(currentSize.X - 3, currentSize.Y - 3);
			window.Mode = Window.ModeEnum.Maximized;
			window.Borderless = false;
			//DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
			//DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
		}
		public static void ChangeToWindowedBorderless(Window window)
		{
			window.Mode = Window.ModeEnum.Fullscreen;
			window.Borderless = true;
		}
		public static void ChangeToExclusiveFullscreen(Window window)
		{
			window.Mode = Window.ModeEnum.ExclusiveFullscreen;
			window.Borderless = false;
		}

	}
}
