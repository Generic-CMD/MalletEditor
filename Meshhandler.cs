using Gizmo3DPlugin;
using Godot;
using System;
using System.Drawing.Text;
using System.Linq.Expressions;

public partial class Meshhandler : StaticBody3D
{
    private GlobalSignals _globalSignals;
    private PanelContainer propertiesPanel;
    private Node3D root;
    private PackedScene GizmoScene;
    private Gizmo3D GizmoInstance;
    private TileCacheGlobal tileCache;
    private float CameraZoom;
    public override void _Ready()
    {
        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        GizmoInstance = GetNode<Gizmo3D>("/root/Root/Gizmo3D");

        CameraZoom = tileCache.zoom;
        SetMeta("Selected", false);
        SetMeta("BeingMoved", false);
        _globalSignals = GetNode<GlobalSignals>("/root/GlobalSignals");
        GizmoScene = GD.Load<PackedScene>("res://gizmo.tscn");
        _globalSignals.NewSelection += NewMeshSelected;
        propertiesPanel = GetNode<PanelContainer>("/root/Root/CanvasLayer/proppanel");
    }

    public override void _Process(double delta)
    {
        if ((bool)GetMeta("Selected"))
        {
            //GizmoInstance.Scale = new Vector3(CameraZoom * 100, CameraZoom * 100, CameraZoom * 100); 
            // GizmoInstance.Scale = new Vector3(100, 100, 100);
        }

    }
    private void NewMeshSelected(string name)
    {
        var mesh = GetNode<MeshInstance3D>("mesh_body");
        if (tileCache.GlobalDragging)
        {
            return;
        }
        if (Name == name)
        {
            if ((bool)GetMeta("Selected"))
            {
                var highlightedMat = GD.Load<Shader>("res://outline.gdshader");

                ShaderMaterial outlineMaterial = new ShaderMaterial();
                outlineMaterial.Shader = highlightedMat;
                mesh.MaterialOverlay = outlineMaterial;
                GizmoInstance.Select(this);
                
                AppearPropertyMenu();
            }
            else
            {
                SetMeta("Selected", false);
                mesh.MaterialOverlay = null;
                GizmoInstance.Deselect(this);
                DetachPropertyMenu();
            }
        }
        //else if (name == "notarget")
        //{
        //    SetMeta("Selected", false);
        //    mesh.MaterialOverlay = null;
        //    DetachPropertyMenu();
        //}

    }
    private void AppearPropertyMenu()
    {
        //try
        //{
        //    var thing = GetNode("posgizmo");
        //    if (thing != null)
        //    {
        //        return;
        //    }
        //}
        //catch (Exception e)
        //{
        //    return;
        //}

        propertiesPanel.Visible = true;
        //GizmoInstance = (Node3D)GizmoScene.Instantiate();
        //AddChild(GizmoInstance);
        //GizmoInstance.Visible = true;
        //GD.Print($"Camera Zoom {CameraZoom}");
        //GD.Print(GizmoInstance);
        }

    private void DetachPropertyMenu()
    {

        propertiesPanel.Visible = false;

        GizmoInstance.Visible = false;
        RemoveChild(GizmoInstance);
        GizmoInstance.QueueFree();
    }

}
