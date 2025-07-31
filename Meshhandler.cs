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
        init();
    }
    public void init()
    {
        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        GizmoInstance = GetNode<Gizmo3D>("/root/Root/Gizmo3D");
        GD.Print("Ready HAS RUN!!");
        CameraZoom = tileCache.zoom;
        SetMeta("Selected", false);
        SetMeta("IsTerrain", false);
        SetMeta("BeingMoved", false);
        _globalSignals = GetNode<GlobalSignals>("/root/GlobalSignals");
        GizmoScene = GD.Load<PackedScene>("res://gizmo.tscn");
        _globalSignals.NewSelection += NewMeshSelected;
        propertiesPanel = GetNode<PanelContainer>("/root/Root/CanvasLayer/proppanel");

        if (Name == "mesh0")
        {
            SetMeta("IsTerrain", true);
        }
        else
        {
            SetMeta("IsTerrain", false);
        }
    }

    private void NewMeshSelected(string name, Node parent)
    {

        if (GizmoInstance.Editing || GizmoInstance.Hovering)
        {
            return;
        }
        else if (name == "notarget")
        {
            GizmoInstance.ClearSelection();
            propertiesPanel.Visible = false;
            DetachPropertyMenu();
            return;
        }

        var meshBody = parent.GetNode(name);
        if (((bool)meshBody.GetMeta("IsTerrain") && !tileCache.EditTerrain))
        {
            return; 
        }

        else if (Name != name && !Input.IsActionPressed("group_select"))
        {
            DetachPropertyMenu();
            return;
        }
        else if (Name == name && GetParent() == parent)
        {
            if (!Input.IsActionPressed("group_select"))
            {
                GizmoInstance.ClearSelection();
            }

            AppearPropertyMenu();
        }
    }
    private void AppearPropertyMenu()
    {
        GizmoInstance.Select(this);
        if (!(bool)GetMeta("Selected"))
        {
            propertiesPanel.Visible = true;
            GD.Print("Past Prop Panel");
            SetMeta("Selected", true);
        }
    }

    private void DetachPropertyMenu()
    {
        GizmoInstance.Deselect(this);
        if ((bool)GetMeta("Selected"))
        {
            SetMeta("Selected", false);
        }
        
        GD.Print("Past Prop Panel B");
    }

}
    