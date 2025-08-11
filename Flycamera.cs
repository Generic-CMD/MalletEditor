using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Gizmo3DPlugin;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using GodotCollections = Godot.Collections;

public partial class Flycamera : Camera3D
{
    private PropertyMenu PropertyMenu;
    private MeshInstance3D targetSphere;
    private List<Node3D> SelectedObjects;
    private TileCacheGlobal tileCache;

    Gizmo3D GizmoInstance;

    private float Zoom;
    Node3D cameraorbit;
    Node3D cameramain;
    float CameraSpeed = 0.02f;
    private Vector2 _rotation = Vector2.Zero;
    Vector2 mouseDelta;
    public override void _UnhandledInput(InputEvent @event)
    {
        var rot_x = 0.0f;
        var rot_y = 0.0f;
        float zoomSpeed = 9.0f * (Zoom / 80);
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
        {
            switch (mouseEvent.ButtonIndex)
            {
                case MouseButton.WheelUp:
                    targetSphere.Scale = new Vector3(zoomSpeed / 10, zoomSpeed / 10, zoomSpeed / 10);
                    Position += new Vector3(0, 0, -zoomSpeed);
                    Position = new Vector3(0, 0, Mathf.Clamp(Position.Z, 1, 6000));
                    Zoom = Position.Z;
                    break;
                case MouseButton.WheelDown:
                    targetSphere.Scale = new Vector3(zoomSpeed / 10, zoomSpeed / 10, zoomSpeed / 10);
                    Position += new Vector3(0, 0, zoomSpeed);
                    Position = new Vector3(0, 0, Mathf.Clamp(Position.Z, 1, 6000));
                    Zoom = Position.Z;
                    break;
            }
        }
        if (Input.IsActionJustPressed("center_camera"))
        {
            cameramain.Position = GizmoInstance.Position;
        }
        if (Input.IsActionJustPressed("mouse_right"))
        {
            var raycastPrint = MouseRay();
            if (raycastPrint.Count != 0)
            {
                cameramain.Position = (Vector3)raycastPrint["position"];
            }
        }
        if (Input.IsActionPressed("camera_pan") && (@event is InputEventMouseMotion motionEvent))
        {
            rot_x = motionEvent.Relative.X * CameraSpeed;
            rot_y = motionEvent.Relative.Y * CameraSpeed;

            cameramain.RotateObjectLocal(Vector3.Down, rot_x);
            cameraorbit.RotateObjectLocal(Vector3.Left, rot_y);

        }

        bool GroupSelect = Input.IsActionPressed("group_select", true);
        bool SingleSelect = Input.IsActionJustPressed("mouse_left",true);
        
        if (SingleSelect || GroupSelect)
        {
            var rayCast = MouseRay();

            if (GizmoInstance.Hovering || GizmoInstance.Editing)
            {
                return;
            }
            if (rayCast.Count == 0 && SingleSelect)
            {
                DeselectAllObjects();
                return;
            }

            var collider = (Node3D)rayCast["collider"];
            var StormworksObject = collider.GetParent<Node3D>();

            if (StormworksObject is ISelectable SelectableObject)
            {
                //TODO: We are keeping track of the selected objects
                //over 3 classes, we should probably unify these into one
                //or at least one reference of the list of the selected objects
                //which is then passed to each
                if (!SelectedObjects.Contains(StormworksObject))
                {
                    if (SingleSelect)
                    {
                        DeselectAllObjects();
                    }

                    PropertyMenu.Select(StormworksObject);
                    GizmoInstance.Select(StormworksObject);
                    SelectedObjects.Add(StormworksObject);
                    GD.Print($"Selected Object {StormworksObject} new Selected List is {SelectedObjects}");
                }
                else
                {
                    if (GroupSelect)
                    {
                        //    PropertyMenu.Deselect();
                        GizmoInstance.Deselect(StormworksObject);
                        SelectedObjects.Remove(StormworksObject);
                    }
                }
                //else
                //{
                //    GizmoInstance.Deselect(StormworksObject);
                //    SelectedObjects.Remove(StormworksObject);
                //    PropertyMenu.Deselect();
                //    GD.Print($"Deselected Object {StormworksObject} new Selected List is {SelectedObjects}");
                //}

            }

        }
    }
    private void DeselectAllObjects()
    {
        foreach (Node3D Object in SelectedObjects)
        {
            GizmoInstance.Deselect(Object);
            PropertyMenu.Deselect();
        }
        SelectedObjects.RemoveAll(x => x != null);
    }

    public override void _Ready()
    {
        cameraorbit = GetParent<Node3D>();
        cameramain = cameraorbit.GetParent<Node3D>();
        GizmoInstance = GetNode<Gizmo3D>("/root/Root/Gizmo3D");

        SelectedObjects = new List<Node3D>();
        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        Zoom = tileCache.zoom;
        targetSphere = (MeshInstance3D)cameramain.GetNode("target");

        PropertyMenu = GetNode<PropertyMenu>("/root/Root/CanvasLayer/PropertyContainer/PropertyMenu");

        GizmoInstance.TransformBegin += HandleTransformBegin;
        GizmoInstance.TransformEnd += HandleTransformEnd;

    }

    private void HandleTransformBegin(int mode)
    {

    }
    private void HandleTransformEnd(int mode)
    {

    }

    private void OrbitCameraMode()
    {
    }

    private GodotCollections::Dictionary MouseRay()
    {
        var mousePos = GetViewport().GetMousePosition();
        var rayLength = 10000;
        var from = ProjectRayOrigin(mousePos);
        var to = from + ProjectRayNormal(mousePos) * rayLength;
        var space = GetWorld3D().DirectSpaceState;
        var rayQuery = new PhysicsRayQueryParameters3D();
        rayQuery.From = from;
        rayQuery.To = to;
        var raycastResult = space.IntersectRay(rayQuery);
        //var collider = (Node)raycastResult["collider"];
        //if (collider.Name == "x_arrow" || collider.Name == "y_arrow" || collider.Name == "z_arrow")
        //{
        //    return new GodotCollections::Dictionary();
        //}

        GD.Print(raycastResult);
        return raycastResult;
    }




    //private void FlyCameraMode()
    //{
    //    var direction = Vector3.Zero;
    //    var targetVelocity = Vector3.Zero;
    //    const int SPEED = 5;
    //    const float CameraSpeed = 5.0f;
    //    const float rayLength = 1000;
    //    var lookCast = Vector3.Zero;
    //    var mousePos = GetViewport().GetMousePosition();
    //    if (Input.IsActionPressed("camera_right")) //Move Right
    //    {
    //        direction.X += 1.0f;
    //        //	GD.Print("Camera Right");
    //    }
    //    if (Input.IsActionPressed("camera_left")) //Move Left
    //    {
    //        direction.X -= 1.0f;
    //        //	GD.Print("Camera Left");
    //    }
    //    if (Input.IsActionPressed("camera_forward")) //Move Forward
    //    {
    //        direction.Z -= 1.0f;
    //        //	GD.Print("Camera Forward");
    //    }
    //    if (Input.IsActionPressed("camera_back")) //Move Back
    //    {
    //        direction.Z += 1.0f;
    //        //	GD.Print("Camera Back");
    //    }
    //    if (Input.IsActionPressed("camera_pan")) //Pan Camera
    //    {
    //        mousePos = GetViewport().GetMousePosition();
    //        var from = ProjectRayOrigin(mousePos);
    //        var to = from + ProjectRayNormal(mousePos) * rayLength;

    //        lookCast = to;

    //        var T = GlobalTransform.LookingAt(to, Vector3.Up);
    //        var targetEuler = T.Basis.GetEuler();
    //        var tempRotation = Vector3.Zero;
    //        tempRotation.Y = (float)Mathf.LerpAngle(Rotation.Y, targetEuler.Y, delta * CameraSpeed);
    //        tempRotation.X = (float)Mathf.LerpAngle(Rotation.X, targetEuler.X, delta * CameraSpeed);
    //        tempRotation.Z = (float)Mathf.LerpAngle(Rotation.Z, targetEuler.Z, delta * CameraSpeed);

    //        Rotation = tempRotation;
    //    }


    //    if (direction != Vector3.Zero)
    //    {
    //        direction = direction.Normalized();
    //    }

    //    direction = Basis * direction;

    //    targetVelocity.X = direction.X * SPEED;
    //    targetVelocity.Y = direction.Y * SPEED;
    //    targetVelocity.Z = direction.Z * SPEED;

    //    Position += targetVelocity;

    //}
}

