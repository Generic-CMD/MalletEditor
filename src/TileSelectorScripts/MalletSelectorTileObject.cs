using System.Collections.Generic;
using Godot;
using Mallet.src.Singletons;

public partial class MalletSelectorTileObject : PanelContainer
{

	Button button;
	ColorRect selectedrect;
	[Export] private Label label;

	private List<string> tilesSelected;
	public override void _Ready()
	{

		button = (Button)GetNode("checkbutton");
		selectedrect = (ColorRect)GetNode("selectedrect");

		button.Pressed += buttonpressed;


	}
	public void buttonpressed()
	{
		selectedrect.Visible = !selectedrect.Visible;
		if (selectedrect.Visible)
		{
			EditorState.LoadedTiles.Add(Name);
		}
		else
		{
			EditorState.LoadedTiles.Remove(Name);
		}
	}
	public void ApplySVG(ImageTexture texture)
	{
		TextureRect tileSVG = GetNode<TextureRect>("tilesvg");
		tileSVG.Texture = texture;
		// var color = texture.GetImage().GetPixel(30, 3);
		// GD.Print(color);
		// color.A = 1;
		// label.RemoveThemeColorOverride("font_color");
		// label.AddThemeColorOverride("font_color",color.Inverted());
	}

}
