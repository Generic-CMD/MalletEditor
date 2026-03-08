using System;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Resources;

namespace Mallet.src.Classes.PropertyMenu.Extensions.Lights
{
	public class LightPropertyExtension(IStormworksLight light) : IPropertyMenuExtension
	{
		private readonly IStormworksLight AttachedLight = light;
		private TreeItem Root;

		private Action<Color> SetColorCallback => AttachedLight.SetColor;

		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Light");

			Root = extensionRoot.CreateChild();
			Root.SetText(0, "Set Color");
			Root.AddButton(1, GodotResourceServer.Get<Texture2D>("res://icons/color_icon.svg"));
		}
		public void HandleItemEdited(TreeItem editedItem) { }
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex)
		{
			if (clickedButton == Root)
			{
				ColorPickerDialog.Instance(SetColorCallback, AttachedLight.LightColor);
			}
		}
	}
}
