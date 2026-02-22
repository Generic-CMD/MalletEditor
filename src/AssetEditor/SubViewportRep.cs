using Godot;
using Mallet.src.AssetEditor;
using Mallet.src.Classes.Tile;
using Mallet.src.Static;
using System;
using System.Drawing;

public partial class SubViewportRep : StormworksTileBase //HACK: Potentially consolidate with asset editor scene
{

	private Node3D representitiveAsset;

	[Export]
	private Node3D ZoomElement;

	public SubViewportRep(string serializationIdentifier) : base(serializationIdentifier)
	{
	}

	public void RenderAsset(string assetPointerPath)
	{
		var representitiveAsset = MalletAsset.InitializeAsset(assetPointerPath,this);
		var bounds = ProjectResourceResolver.CalculateSpatialBounds(representitiveAsset);
		var goalZoom = bounds.Size.X * 4; //HACK: find a better way to zoom
		ZoomElement.Position = new Vector3(0,0,goalZoom);
		AddChild(representitiveAsset);
	}

	public void DestroyAsset()	
	{
		if (representitiveAsset != null)
		{
			RemoveChild(representitiveAsset);
			representitiveAsset.QueueFree();
		}
	}
}
