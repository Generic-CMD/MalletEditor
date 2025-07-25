using Godot;
using System;
using System.Drawing.Text;

public partial class Gizmohandler : Node3D
{
    private MeshInstance3D x_arrow;
    private MeshInstance3D y_arrow;
    private MeshInstance3D z_arrow;
    private Shader highlightedMat;
    private ShaderMaterial outlineMaterial;
    private bool gizmoinuse;
    private bool xinuse;
    private bool yinuse;
    private bool zinuse;
    private Vector2 mouseposlast;
    private StaticBody3D parent;
    private Vector3? lastDragPoint = null;
    private Camera3D camera;
    private TileCacheGlobal GlobalVariables;
    private bool dragging;
    public override void _Ready()
    {
        GlobalVariables = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        GD.Print("Run Ready");
        x_arrow = GetNode<StaticBody3D>("x_arrow").GetNode<MeshInstance3D>("x_arrow");
        y_arrow = GetNode<StaticBody3D>("y_arrow").GetNode<MeshInstance3D>("y_arrow");
        z_arrow = GetNode<StaticBody3D>("z_arrow").GetNode<MeshInstance3D>("z_arrow");
        highlightedMat = GD.Load<Shader>("res://highlight.gdshader");
        outlineMaterial = new ShaderMaterial();
        GD.Print("Run Ready2");
        outlineMaterial.Shader = highlightedMat;
        parent = (StaticBody3D)GetParent();
        camera = GetViewport().GetCamera3D();
        GD.Print($"Parent Is: {parent}");


        GD.Print("Run Ready FInal");
    }
    public override void _Process(double delta)
    {
        var mousePos = GetViewport().GetMousePosition();
        var mouseDelta = mousePos - mouseposlast;
        var meshAttached = GetParent();
        //GD.Print($"mOUSE pOS: {mousePos}");
        if (Input.IsActionPressed("mouse_left"))
        {
            if (gizmoinuse)
            {
                GlobalVariables.GlobalDragging = true;
                meshAttached.SetMeta("BeingMoved", true);
                if (xinuse)
                {
                    MoveAlongAxis(GizmoAxis.X);
                    //GD.Print($"mOUSE pOS: {mousePos}");
                    //var pos = new Vector3((mouseDelta.X * 1.0f), 0, 0);
                    //parent.Position += pos;
                }
                if (yinuse)
                {
                    MoveAlongAxis(GizmoAxis.Y);
                }
                if (zinuse)
                {
                    MoveAlongAxis(GizmoAxis.Z);
                }
            }
        }
        mouseposlast = mousePos;
    }
    private void _on_x_arrow_mouse_entered()
    {
        GD.Print(" X Mouse Entered");
        x_arrow.MaterialOverlay = outlineMaterial;
        gizmoinuse = true;
        xinuse = true;
    }
    private void _on_x_arrow_mouse_exited()
    {
        GD.Print("X Mouse Exit");
        x_arrow.MaterialOverlay = null;
        gizmoinuse = false;
        xinuse = false;
    }

    private void _on_y_arrow_mouse_entered()
    {
        GD.Print("Y Mouse Entered");
        y_arrow.MaterialOverlay = outlineMaterial;
        gizmoinuse = true;
        yinuse = true;
    }
    private void _on_y_arrow_mouse_exited()
    {
        GD.Print("Y Mouse Exit");
        y_arrow.MaterialOverlay = null;
        yinuse = false;
        gizmoinuse = false;
    }

    private void _on_z_arrow_mouse_entered()
    {
        GD.Print("Z Mouse Entered");
        z_arrow.MaterialOverlay = outlineMaterial;
        gizmoinuse = true;
        zinuse = true;
    }
    private void _on_z_arrow_mouse_exited()
    {
        GD.Print("Z Mouse Exit");
        z_arrow.MaterialOverlay = null;
        gizmoinuse = false;
        zinuse = false;
    }



    public enum GizmoAxis
    {
        X,
        Y,
        Z
    }

    private void MoveAlongAxis(GizmoAxis axis)
    {
        if (!Input.IsActionPressed("mouse_left"))
        {
            lastDragPoint = null;
            return;
        }

        Vector2 mousePos = GetViewport().GetMousePosition();
        Vector3 rayOrigin = camera.ProjectRayOrigin(mousePos);
        Vector3 rayDir = camera.ProjectRayNormal(mousePos);

        Vector3 axisVector;
        Plane dragPlane;

        switch (axis)
        {
            case GizmoAxis.X:
                axisVector = Vector3.Right;
                dragPlane = new Plane(Vector3.Up, parent.GlobalPosition); // Horizontal plane (XZ)
                break;
            case GizmoAxis.Y:
                axisVector = Vector3.Up;
                dragPlane = new Plane(Vector3.Forward, parent.GlobalPosition); // Vertical plane (XY)
                break;
            case GizmoAxis.Z:
                axisVector = Vector3.Back; // Or Vector3.Forward depending on your orientation
                dragPlane = new Plane(Vector3.Up, parent.GlobalPosition); // Also horizontal (XZ)
                break;
            default:
                return;
        }

        Vector3? hit = dragPlane.IntersectsRay(rayOrigin, rayDir);

        if (hit != null)
        {
            if (lastDragPoint != null)
            {
                Vector3 worldDelta = hit.Value - lastDragPoint.Value;

                float movement = worldDelta.Dot(axisVector);
                parent.GlobalPosition += axisVector * movement;
            }
            lastDragPoint = hit;
        }
        
    }



}
