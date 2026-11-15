using Godot;
using Mallet.src.Classes.Tile;
using Mallet.src.Static;

public partial class SubViewportRep : Node3D //HACK: Potentially consolidate with asset editor scene
{

	private Node3D representitiveAsset;

	[Export]
	private Node3D ZoomElement;

	public void RenderAsset(string assetPointerPath)
	{
		DestroyAsset();
		representitiveAsset = MalletAsset.InitializeAsset(assetPointerPath);
		AddChild(representitiveAsset);
		var bounds = ProjectResourceResolver.CalculateSpatialBounds(representitiveAsset);
		var goalZoom = bounds.Size.X * 2;  //HACK: find a better way to zoom
		ZoomElement.Position = new Vector3(0, 0, goalZoom);
	}

	public void DestroyAsset()
	{
		if (representitiveAsset != null)
		{
			RemoveChild(representitiveAsset);
			representitiveAsset.QueueFree();
			representitiveAsset = null;
		}
	}
}
