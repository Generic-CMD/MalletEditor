using Accessibility;
using Godot;
using System;

public partial class ViewMenuHandler : PopupMenu
{
    private enum ViewMenuTabs
    { 
        toolbar,
        frame,
        orbit, 
        free,
        phys,
        ocean
    }

    private bool ShowPhys = false;
    private bool ShowOcean = true;
    public event EventHandler<ViewMenuEventArgs> ShowPhysChanged;

    public override void _Ready()
    {
        IdPressed += TabPressed;
    }

    private void TabPressed(long id)
    {
        GD.Print("View Tab Pressed with ID " + id);
        switch (id)
        {
            case (int)ViewMenuTabs.phys:
                ShowPhys = !ShowPhys;
                ShowPhysChanged?.Invoke(this, new ViewMenuEventArgs(ShowPhys));
                break;
            case (int)ViewMenuTabs.ocean:
                var oceanObject = GetNode<Node3D>("/root/Root/Environment/Tiles/ocean");
                CollisionShape3D oceanCObject = oceanObject.GetNode<CollisionShape3D>("oceanPhys/physobject");
                ShowOcean = !ShowOcean;
                oceanObject.Visible = ShowOcean;
                oceanCObject.Disabled = !ShowOcean;

                break;
        }
    }


}
public partial class ViewMenuEventArgs : EventArgs
{
    public bool ShowPhys {get; set;}
    public ViewMenuEventArgs(bool showPhys)
    {
        ShowPhys = showPhys;
    }
}