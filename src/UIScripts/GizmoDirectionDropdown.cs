using System;
using Gizmo3DPlugin;
using Godot;

public partial class GizmoDirectionDropdown : OptionButton
{
    private long CurrentIndex;
    private enum GizmoTransformStates
    {
        Global,
        Local
    }
    private Gizmo3D gizmo;
    public override void _Ready()
    {
        gizmo = GetNode<Gizmo3D>("/root/Root/Gizmo3D");
        ItemSelected += NewStateSelected;
    }
    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed("change_gizmo_direction"))
        {
            GizmoTransformStates NewIndex = GizmoTransformStates.Global;
            switch (CurrentIndex)
            {
                case (int)GizmoTransformStates.Global:
                    NewIndex = GizmoTransformStates.Local;
                    break;
                case (int)GizmoTransformStates.Local:
                    NewIndex = GizmoTransformStates.Global;
                    break;
            }

            NewStateSelected((long)NewIndex);
            Selected = (int)NewIndex;
        }
    }
    private void NewStateSelected(long index)
    {
        CurrentIndex = index;   
        switch (index)
        {
            case (int)GizmoTransformStates.Global:
                gizmo.UseLocalSpace = false;
                break;
            case (int)GizmoTransformStates.Local:
                gizmo.UseLocalSpace = true;
                break;
        }
    }
}
