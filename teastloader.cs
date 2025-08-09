using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.Mesh;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Converters;
using System;

public partial class teastloader : MeshInstance3D, IPropertyMenu
{
    // Called when the node enters the scene tree for the first time.
    public event EventHandler LocalTransformChanged;
    public override void _Ready()
	{

	}
    public override void _Notification(int what)
    {
        if (what == NotificationLocalTransformChanged)
        {
            LocalTransformChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public void GetPropertyTree(TreeItem tree)
    {

    }
    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
	}
}
