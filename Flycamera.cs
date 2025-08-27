using System.Collections.Generic;
using System.Linq;
using Gizmo3DPlugin;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Singletons;
using GodotCollections = Godot.Collections;

public partial class Flycamera : Camera3D
{
	private PropertyMenu PropertyMenu;
	private MeshInstance3D targetSphere;
	private List<Node3D> SelectedObjects;
	private ActionManager actionManager;
	private TransformAction partialTransform;

	Gizmo3D GizmoInstance;

	private float Zoom;
	Node3D ToolNode;
	TreeBrush TreeTool;
	Node3D cameraorbit;
	Node3D cameramain;
	
	private Vector2 _rotation = Vector2.Zero;
	Vector2 mouseDelta;
	public override void _UnhandledInput(InputEvent @event)
	{

		float zoomSpeed = 9.0f * (Zoom / 80);
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
		{
			switch (mouseEvent.ButtonIndex)
			{
				case MouseButton.WheelUp:
					targetSphere.Scale = new Vector3(zoomSpeed / 10, zoomSpeed / 10, zoomSpeed / 10);
					Position += new Vector3(0, 0, -zoomSpeed);
					Position = new Vector3(0, 0, Mathf.Clamp(Position.Z, 1, 10000));
					Zoom = Position.Z;
					break;
				case MouseButton.WheelDown:
					targetSphere.Scale = new Vector3(zoomSpeed / 10, zoomSpeed / 10, zoomSpeed / 10);
					Position += new Vector3(0, 0, zoomSpeed);
					Position = new Vector3(0, 0, Mathf.Clamp(Position.Z, 1, 10000));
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

		if (Input.IsActionJustPressed("delete"))
		{
			if (SelectedObjects.Count == 0)
			{
				return;
			}
            ActionManager actionManager = GetNode<ActionManager>("/root/Root/ActionManager");
            var DeletedList = new List<Node3D>();
            foreach (var obj in SelectedObjects.ToList())
			{
				

				DeletedList.Add(obj);



				if (obj is ISelectable Selectableobj)
				{
					GizmoInstance.Deselect(obj);
					SelectedObjects.Remove(obj);
				}   
			}
            DeleteAction deleteA = new DeleteAction(DeletedList);
            deleteA.Redo();

            actionManager.Add(deleteA);
            PropertyMenu.Deselect();
        }

		bool GroupSelect = Input.IsActionPressed("group_select", true);
		bool SingleSelect = Input.IsActionJustPressed("mouse_left",true);
		
		if (SingleSelect || GroupSelect)
		{
			var rayCast = MouseRay();
			if (GlobalVariables.ActiveTool != Mallet.src.Enum.ToolType.Transform)
			{
				return;
			}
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
		
		Zoom = GlobalVariables.Zoom;
		targetSphere = (MeshInstance3D)cameramain.GetNode("target");

		PropertyMenu = GetNode<PropertyMenu>("/root/Root/CanvasLayer/PropertyContainer/PropertyMenu");

		ToolNode = GetNode<Node3D>("/root/Root/Tools/");
		TreeTool = ToolNode.GetNode<TreeBrush>("TreeBrush");

		actionManager = GetNode<ActionManager>("/root/Root/ActionManager");

		GizmoInstance.TransformBegin += HandleTransformBegin;
		GizmoInstance.TransformEnd += HandleTransformEnd;
		GizmoInstance.Mode = Gizmo3D.ToolMode.Move;
	}

	private void HandleTransformBegin(int mode)
	{
		GD.Print("BEGIN");
		partialTransform = new TransformAction();
		partialTransform.CaptureStartingTransforms(SelectedObjects);
	}
	private void HandleTransformEnd(int mode)
	{
		GD.Print("END");
		partialTransform.CaptureEndingTransforms(SelectedObjects);
		actionManager.Add(partialTransform);
	}

	private void OrbitCameraMode()
	{
	}

    public override void _Process(double delta)
    {
		if (GlobalVariables.ActiveTool == Mallet.src.Enum.ToolType.Tree)
		{
			var MouseRayCall = MouseRay();

            if ( MouseRayCall.Count == 0)
            {
				return;
            }
            Vector3 MouseRayPos = (Vector3)MouseRayCall["position"];
            TreeTool.BrushObject.Position = MouseRayPos;
			MultiMeshInstance3D TreeInstance = null;

            Node3D Collider = (Node3D)MouseRayCall["collider"];

			if (Collider.Name != "oceanPhys")
			{
                TreeInstance = Collider.GetParent().GetParent()?.GetNode<MultiMeshInstance3D>("TileTrees") ?? null;
            }
			
			if (TreeInstance != null)
			{
				TreeTool.TargetTrees = TreeInstance;
				if (Input.IsActionPressed("mouse_left") && IsProcessingUnhandledInput())
				{
                    TreeTool.RunToolFunction();
                }
			}
        }
		UpdateCamera(delta);

    }

	private void UpdateCamera(double delta)
	{
		var fDelta = (float)delta;
        if (Input.IsActionPressed("camera_pan") && IsProcessingUnhandledInput())
        {
            var mouseDelta = Input.GetLastMouseVelocity();
			var CameraSpeedX = 0.01f * GlobalVariables.CameraXSens;
            var CameraSpeedY = 0.009f * GlobalVariables.CameraYSens;
            var rot_x = -mouseDelta.X;
            var rot_y = -mouseDelta.Y;

		
			float cameramainRotX = cameramain.Rotation.X;
			float cameraorbitRotY = cameraorbit.Rotation.Y;

            cameramain.RotateObjectLocal(Vector3.Down, Mathf.Lerp(cameramainRotX,(float)rot_x,-fDelta* CameraSpeedX));
            cameraorbit.RotateObjectLocal(Vector3.Left, Mathf.Lerp(cameraorbitRotY, (float)rot_y,-fDelta* CameraSpeedY));

        }
    }

	private GodotCollections::Dictionary MouseRay()
	{
		var mousePos = GetViewport().GetMousePosition();
		var rayLength = 100000;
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
		GD.Print($"Mouse ray result: {raycastResult}");	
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


