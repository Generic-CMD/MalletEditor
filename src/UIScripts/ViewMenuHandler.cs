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
        phys
    }

    private bool ShowPhys = false;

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