using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using Gizmo3DPlugin;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Singletons;
using GodotCollections = Godot.Collections;

public partial class EditorCamera : Camera3D
{
	[Export]
	private PropertyMenu PropertyMenu;

	/// <summary>
	/// How long to hold down the camera move to raycast action before it becomes continuous.
	/// (In milliseconds)
	/// </summary>
	[Export]
	private UInt64 HoldDownCameraMoveDelay = 200;

	/// <summary>
	/// How fast the camera target position will move towards the raycast point.
	/// As a fraction of the total distance (between current target point and raycast point) per second.
	/// </summary>
	/// So a value of 1 would cause the camera target point to move at such a speed it would reach the target after one second.
	/// Note though that this won't actually happen as, when the camera moves, the target moves also so it won't ever be reached.
	/// <remarks>
	/// 
	[Export] float HoldDownCameraMoveSpeed = 2f;

	/// <summary>
	/// The time when the move camera action was first activated.
	/// </summary>
	private UInt64 HoldDownCameraMoveStartTime;

	private MeshInstance3D targetSphere;
	private List<Node3D> SelectedObjects;
	private ActionManager actionManager;
	private TransformAction partialTransform;

	Gizmo3D GizmoInstance;

	private float Zoom;
	Node3D ToolNode;
	TreeBrush TreeTool;
	Node3D cameraOrbit;
	Node3D cameraMain;
	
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
			cameraMain.Position = GizmoInstance.Position;
		}
		if (Input.IsActionJustPressed("mouse_right"))
		{
			HoldDownCameraMoveStartTime = Time.GetTicksMsec();

			var raycastPrint = MouseRay();
			if (raycastPrint.Count != 0)
			{
				cameraMain.Position = (Vector3)raycastPrint["position"];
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

				if (obj is ISelectable)
				{
					GizmoInstance.Deselect(obj);
					SelectedObjects.Remove(obj);
				}   
			}
			DeleteAction deleteA = new(DeletedList);
			deleteA.Redo();

			actionManager.Add(deleteA);
			PropertyMenu.Deselect();
		}

		bool GroupSelect = Input.IsActionPressed("group_select", true);
		bool SingleSelect = Input.IsActionJustPressed("mouse_left",true);
		
		if (SingleSelect || GroupSelect)
		{
			var rayCast = MouseRay();
			if (EditorState.ActiveTool != Mallet.src.Enum.ToolType.Transform)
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

					PropertyMenu.Select(SelectableObject);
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
		cameraOrbit = GetParent<Node3D>();
		cameraMain = cameraOrbit.GetParent<Node3D>();
		GizmoInstance = GetNode<Gizmo3D>("/root/Root/Gizmo3D");

		SelectedObjects = new List<Node3D>();
		
		Zoom = EditorState.Zoom;
		targetSphere = (MeshInstance3D)cameraMain.GetNode("TargetPointer");

		PropertyMenu = PropertyMenu ?? throw new MissingNodeReferenceException("PropertyMenu");

		ToolNode = GetNode<Node3D>("/root/Root/Tools/");
		TreeTool = ToolNode.GetNode<TreeBrush>("TreeBrush");

		actionManager = GetNode<ActionManager>("/root/Root/ActionManager");

		GizmoInstance.TransformBegin += HandleTransformBegin;
		GizmoInstance.TransformEnd += HandleTransformEnd;
		GizmoInstance.Mode = Gizmo3D.ToolMode.Move;
	}

	private void HandleTransformBegin(int mode)
	{
		partialTransform = new TransformAction();
		partialTransform.CaptureStartingTransforms(SelectedObjects);
	}
	private void HandleTransformEnd(int mode)
	{
		partialTransform.CaptureEndingTransforms(SelectedObjects);
		actionManager.Add(partialTransform);
	}

	private void OrbitCameraMode()
	{
	}

	public override void _Process(double delta)
	{
		UpdateCamera(delta);
	}
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseEvent && Input.IsActionPressed("camera_pan"))
		{
			var mouseDelta = mouseEvent.ScreenRelative;
			var CameraSpeedX = 0.01f * EditorPreferences.CameraXSens;
			var CameraSpeedY = 0.009f * EditorPreferences.CameraYSens;
			var rot_x = mouseDelta.X;
			var rot_y = mouseDelta.Y;

			float cameraMainRotX = cameraMain.Rotation.X;
			float cameraOrbitRotY = cameraOrbit.Rotation.Y;

			cameraMain.RotateObjectLocal(Vector3.Down, Mathf.Lerp(cameraMainRotX, (float)rot_x,  CameraSpeedX));
			cameraOrbit.RotateObjectLocal(Vector3.Left, Mathf.Lerp(cameraOrbitRotY, (float)rot_y, CameraSpeedY));
		}
	}

	private void UpdateCamera(double delta)
	{
		var fDelta = (float)delta;

		if (Input.IsActionPressed("mouse_right") && Time.GetTicksMsec() > HoldDownCameraMoveStartTime + HoldDownCameraMoveDelay)
		{
			// When the move action is held down, move the camera continuously.

			var raycastPrint = MouseRay();
			if (raycastPrint.Count != 0)
			{
				var target = (Vector3)raycastPrint["position"];
				var difference = target - cameraMain.Position;

				// Multiply by delta time so the speed is not affected by frame rate.
				// Clamp the delta so lag spikes don't cause huge movements.
				var clampedDelta = Mathf.Min((float)delta, 0.25f);
				cameraMain.Position += difference * clampedDelta * HoldDownCameraMoveSpeed;
			}
		}
	}

	public GodotCollections::Dictionary MouseRay()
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

		// todo: if there was no hit, try again against the water surface
		// todo: or implement a sea floor for the ray to intersect with.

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
