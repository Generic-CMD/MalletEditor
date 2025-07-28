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
    private Vector3 cameraForward;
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
    }
    public override void _Process(double delta)
    {
        cameraForward = camera.GlobalTransform.Basis.Z.Normalized();
        var mousePos = GetViewport().GetMousePosition();
        var meshAttached = GetParent();
  
    }
    private void _on_x_arrow_mouse_entered()
    {
        GD.Print(" X Mouse Entered");
        x_arrow.MaterialOverlay = outlineMaterial;
    }
    private void _on_x_arrow_mouse_exited()
    {
        GD.Print("X Mouse Exit");
        x_arrow.MaterialOverlay = null;
    }

    private void _on_y_arrow_mouse_entered()
    {
        GD.Print("Y Mouse Entered");
        y_arrow.MaterialOverlay = outlineMaterial;
    }
    private void _on_y_arrow_mouse_exited()
    {
        GD.Print("Y Mouse Exit");
        y_arrow.MaterialOverlay = null;
    }

    private void _on_z_arrow_mouse_entered()
    {
        GD.Print("Z Mouse Entered");
        z_arrow.MaterialOverlay = outlineMaterial;

    }
    private void _on_z_arrow_mouse_exited()
    {
        GD.Print("Z Mouse Exit");
        z_arrow.MaterialOverlay = null;
    }
}
