using System;
using System.Collections.Generic;
using System.Linq;
using Gizmo3DPlugin;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.Tile;
using Mallet.src.Singletons;
using GodotCollections = Godot.Collections;

public partial class EditorCamera : Camera3D
{
	[Export]
	private PropertyMenu PropertyMenu;
	[Export] private Button MoveButton;
	[Export] private Button ScaleButton;
	[Export] private Button RotateButton;
	[Export] private Gizmo3D Gizmo;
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
	[Export] Label3D TileLabel;

	/// <summary>
	/// The time when the move camera action was first activated.
	/// </summary>
	private UInt64 HoldDownCameraMoveStartTime;

	[Export] private MeshInstance3D targetSphere;
	private List<Node3D> SelectedObjects;
	[Export] private ActionManager actionManager;
	private TransformAction partialTransform;

	[Export] Gizmo3D GizmoInstance;
	[Export] MalletEditorServiceProvider MalletEditorServiceProvider;
	private float Zoom;
	private float ZoomSpeed;
	private float HorizontalSensitivity;
	private float VerticalSensitivity;
	private bool HorizontalInvert;
	private bool VerticalInvert;

	[Export] Node3D ToolNode;
	[Export] TreeBrush TreeTool;
	[Export] Node3D cameraOrbit;
	[Export] Node3D cameraMain;

	private Vector2 _rotation = Vector2.Zero;
	Vector2 mouseDelta;

	public override void _UnhandledInput(InputEvent @event)
	{
		#region camera snap to axis

		if (Input.IsActionJustPressed("camera_orient_z"))
		{
				
		}
		#endregion
		#region camera movement and panning
		if (@event is InputEventMouseButton mousePress)
		{
			var actualSpeed = ZoomSpeed * Zoom / 80;
			switch (mousePress.ButtonIndex)
			{
				case MouseButton.WheelUp:
					Position += new Vector3(0, 0, -actualSpeed);
					Position = new Vector3(0, 0, Mathf.Clamp(Position.Z, 1, 10000));
					Zoom = Position.Z;
					targetSphere.Scale = new Vector3(Zoom / 50, Zoom / 50, Zoom / 50);
					break;
				case MouseButton.WheelDown:
					Position += new Vector3(0, 0, actualSpeed);
					Position = new Vector3(0, 0, Mathf.Clamp(Position.Z, 1, 10000));
					Zoom = Position.Z;
					targetSphere.Scale = new Vector3(Zoom / 50, Zoom / 50, Zoom / 50);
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
				TileLabel.Text = MalletEditorServiceProvider.GetTileFromPosition(new Vector2(cameraMain.Position.X,cameraMain.Position.Z))?.Name ?? "No Tile"; //cannot use FindActiveTile() because its position of cursor updates after this is set
			}
		}

		if (@event is InputEventMouseMotion mouseEvent)
		{
			if (Input.IsActionPressed("camera_shift_drag"))
			{
				var panSpeed = 0.003f * Zoom;
				var basis = GlobalTransform.Basis;
				cameraMain.Position -= basis.X * mouseEvent.ScreenRelative.X * panSpeed;
				cameraMain.Position += basis.Y * mouseEvent.ScreenRelative.Y * panSpeed;
			}

			else if (Input.IsActionPressed("camera_pan"))
			{
				int hInvert = 1;
				int vInvert = 1;
				if (HorizontalInvert) hInvert = -1;
				if (VerticalInvert) vInvert = -1;
				var mouseDelta = mouseEvent.ScreenRelative;
				var CameraSpeedX = 0.01f * HorizontalSensitivity / 15 * hInvert;
				var CameraSpeedY = 0.01f * VerticalSensitivity / 15 * vInvert;
				var rot_x = mouseDelta.X;
				var rot_y = mouseDelta.Y;

				float cameraMainRotX = cameraMain.Rotation.X;
				float cameraOrbitRotY = cameraOrbit.Rotation.Y;

				cameraMain.RotateObjectLocal(Vector3.Down, Mathf.Lerp(cameraMainRotX, (float)rot_x, CameraSpeedX));
				cameraOrbit.RotateObjectLocal(Vector3.Left, Mathf.Lerp(cameraOrbitRotY, (float)rot_y, CameraSpeedY));
			}
		}

		#endregion
		#region Selecting & Deleting objects
		if (Input.IsActionJustPressed("deselect"))
		{
			DeselectAllObjects();
		}
		if (Input.IsActionJustPressed("delete"))
		{
			if (SelectedObjects.Count == 0)
			{
				return;
			}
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
		bool SingleSelect = Input.IsActionJustPressed("mouse_left", true);

		if (SingleSelect || GroupSelect)
		{
			var rayCast = MouseRay(select:true);
			if (EditorState.ActiveTool != Mallet.src.Enum.ToolType.Transform) return;
			
			if (GizmoInstance.Hovering || GizmoInstance.Editing) return;
			
			if (rayCast.Count == 0)
			{
				if (SingleSelect) DeselectAllObjects();
				return;
			}

			var collider = (Node3D)rayCast["collider"];
			GD.Print(collider.Name);
			var StormworksObject = collider.GetParent<Node3D>();
			if (StormworksObject is StormworksTile)
			{
				DeselectAllObjects();
				SelectObject(StormworksObject);
				return;
			}
			if (StormworksObject.Visible == false)
			{
				if (StormworksObject is not StormworksPhys) return;
				if (StormworksObject.GetParent() is ISelectable)
				{
					StormworksObject = StormworksObject.GetParent<Node3D>();
				}
			}

			

			if (StormworksObject is StormworksMesh mesh)
			{
				if (mesh.IsTerrain && !EditorState.TerrainSelectable) { DeselectAllObjects(); return; }
				if ((float)StormworksObject.Get("transparency") == 1.0f) { DeselectAllObjects(); return; }
			}

			if (StormworksObject.GetParent() is MalletAsset { IsExposed: false } packedAsset)
			{
				StormworksObject = packedAsset;
			}

			if (StormworksObject.GetParent() is not StormworksTileBase) return;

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

					SelectObject(StormworksObject);
					GD.Print($"Selected Object {StormworksObject} new Selected List is {SelectedObjects}");
				}
				else
				{
					if (GroupSelect)
					{
						DeselectObject(StormworksObject);
					}
					else
					{
						DeselectAllObjects();
					}
				}
			}

		}
		//scalable
		UpdateToolButtons();

		EditorState.SelectedObjects = SelectedObjects;
		#endregion
	}
	private void UpdateToolButtons()
	{
		bool anyNonScalable = SelectedObjects
			.OfType<IStormworksLike>()
			.Any(obj => !obj.Scalable);

		bool anyLocked = SelectedObjects
			.OfType<ISelectable>()
			.Any(obj => obj.Locked);

		MoveButton.Disabled = anyLocked;
		ScaleButton.Disabled = anyNonScalable || anyLocked;
		RotateButton.Disabled = anyLocked;

		if (anyLocked)
		{
			Gizmo.Mode = default;
		}
		else if (anyNonScalable && Gizmo.Mode == Gizmo3D.ToolMode.Scale)
		{
			Gizmo.Mode = Gizmo3D.ToolMode.Move;
		}
	}
	public void SelectObject(Node3D obj)
	{

		PropertyMenu.Select((ISelectable)obj);
		GizmoInstance.Select(obj); //TODO: Inode3D?
		SelectedObjects.Add(obj);
	}
	public void DeselectObject(Node3D obj)
	{
		GizmoInstance.Deselect(obj);
		SelectedObjects.Remove(obj);
		PropertyMenu.Deselect();
		UpdateToolButtons();
	}
	private void DeselectAllObjects()
	{
		foreach (Node3D Object in SelectedObjects)
		{
			GizmoInstance.Deselect(Object);
			PropertyMenu.Deselect();
		}
		SelectedObjects.RemoveAll(x => x != null);
		UpdateToolButtons();
	}
	private void LoadPreferences()
	{
		var json = MalletConfigJSONManager.DeserializeJSON();
		HorizontalSensitivity = (float)json.HorizontalSensitivity;
		VerticalSensitivity = (float)json.VerticalSensitivity;
		HorizontalInvert = (bool)json.HorizontalInvert;
		VerticalInvert = (bool)json.VerticalInvert;
		ZoomSpeed = (float)json.CameraZoom;
	}

	private Node3D ParentNode;
	public override void _Ready()
	{
		LoadPreferences();
		SettingsSaveHandler.OnSettingsSaved += LoadPreferences;
		ParentNode = GetParent<Node3D>();
		SelectedObjects = new List<Node3D>();
		
		targetSphere = (MeshInstance3D)cameraMain.GetNode("TargetPointer");

		PropertyMenu = PropertyMenu ?? throw new MissingNodeReferenceException("PropertyMenu");

		GizmoInstance.TransformBegin += HandleTransformBegin;
		GizmoInstance.TransformEnd += HandleTransformEnd;
		GizmoInstance.Mode = Gizmo3D.ToolMode.Move;


	}
	public override void _ExitTree()
	{
		SettingsSaveHandler.OnSettingsSaved -= LoadPreferences;
		GizmoInstance.TransformBegin -= HandleTransformBegin;
		GizmoInstance.TransformEnd -= HandleTransformEnd;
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
	public override void _Process(double delta)
	{
		UpdateCamera(delta);
	}

	private bool doneX = true;
	private bool doneY = true;
	private bool doneZ = true;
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
		
		// if (Input.IsActionJustPressed("camera_orient_x") || !doneX)
		// {
		// 	doneX = false; 
		// 	var r = ParentNode.Rotation;
		// 	var deg = ParentNode.RotationDegrees;
		// 	ParentNode.Rotation = new Vector3(
		// 		(float)Mathf.LerpAngle((double)r.X,-90d,0.065d),
		// 		(float)Mathf.LerpAngle((double)r.Y,0d,0.065d),
		// 		(float)Mathf.LerpAngle((double)r.Z,0d,0.065d)
		// 		);
		// 	if (deg.X >= -91 && deg.X <= -89)
		// 	{
		// 		doneX = true;
		// 	}
		// }
		// if (Input.IsActionJustPressed("camera_orient_y") || !doneY)
		// {
		// 	doneY = false; 
		// 	var r = ParentNode.Rotation;
		// 	var deg = ParentNode.RotationDegrees;
		// 	ParentNode.Rotation = new Vector3(
		// 		(float)Mathf.LerpAngle((double)r.X,0d,0.065d),
		// 		(float)Mathf.LerpAngle((double)r.Y,-90d,0.065d),
		// 		(float)Mathf.LerpAngle((double)r.Z,0d,0.065d)
		// 	);
		// 	if (deg.Y >= -91 && deg.Y <= -89)
		// 	{
		// 		doneY = true;
		// 	}
		// }
		// if (Input.IsActionJustPressed("camera_orient_z") || !doneZ)
		// {
		// 	doneZ = false; 
		// 	var r = ParentNode.Rotation;
		// 	var deg = ParentNode.RotationDegrees;
		// 	ParentNode.Rotation = new Vector3(
		// 		(float)Mathf.LerpAngle((double)r.X,0d,0.065d),
		// 		(float)Mathf.LerpAngle((double)r.Y,0d,0.065d),
		// 		(float)Mathf.LerpAngle((double)r.Z,-90d,0.065d)
		// 	);
		// 	if (deg.Z >= -91 && deg.Z <= -89)
		// 	{
		// 		doneZ = true;
		// 	}
		// }
	}
	
	public bool IsHiddenTarget(Node collider, bool select)
	{
		if (collider.GetParent() is not Node3D target) return false;
		if (!target.IsVisibleInTree()) return true;
		if (target is GeometryInstance3D geometry && geometry.Transparency >= 1.0f) return true;
		if ((target is not (StormworksMesh or StormworksPhys or MalletAsset)) && !select) return true;
		return false;
	}


	public GodotCollections::Dictionary MouseRay(bool ignoreHidden = true, bool select = false)
	{
		var mousePos = GetViewport().GetMousePosition();
		var rayLength = 100000;
		var from = ProjectRayOrigin(mousePos);
		var to = from + ProjectRayNormal(mousePos) * rayLength;
		var space = GetWorld3D().DirectSpaceState;
		var rayQuery = new PhysicsRayQueryParameters3D();
		rayQuery.From = from;
		rayQuery.To = to;
		var exclude = new GodotCollections::Array<Rid>();
 
		// todo: if there was no hit, try again against the water surface
		// todo: or implement a sea floor for the ray to intersect with.
 
		for (int i = 0; i < 32; i++)
		{
			rayQuery.Exclude = exclude;
			var raycastResult = space.IntersectRay(rayQuery);
			if (raycastResult.Count == 0 || !ignoreHidden) return raycastResult;
			if (!IsHiddenTarget((Node)raycastResult["collider"],select)) return raycastResult;
			exclude.Add((Rid)raycastResult["rid"]);
		}
		return new GodotCollections::Dictionary();
	}
}
