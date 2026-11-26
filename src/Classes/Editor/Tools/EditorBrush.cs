
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Mallet.src.Abstract;

namespace Mallet.src.Classes.Editor
{
    [GlobalClass]
    public abstract partial class EditorBrush : Node3D, IEditorTool
    {
        public enum BrushMode
        {
            Add,
            Erase,
            None
        }

        public BrushMode ModeSelected { get; set; }

        public float BrushRadius { get; set; } = 1f;
        public float Density { get; set; } = 12f;
        public float BrushStrength { get; set; } = 3f;
        protected LineEdit BrushSizeField { get; private set; }
        protected const float MinDensity = 2f;

        [Export]
        public PanelContainer ToolWindow { get; set; }
        

        public bool Active { get; set; }

        public MeshInstance3D BrushObject { get; protected set; }

        private float timeLast;
        private bool unhandledMouse;

        public override void _Ready()
        {
            BrushObject = CreateBrushArea();
            InitializeBrush();
        }

        protected abstract void InitializeBrush();

        public abstract void UseTool();

        protected abstract void Add();
        protected abstract void Erase();

        protected void BindFloatField(LineEdit field, Func<float> variable, Action<float> value)
        {
            field.TextSubmitted += (string text) =>
            {
	            if (float.TryParse(text, out float number) && number >= 0)
	            {
		            value(number);
	            }

                else
                {
	                field.Text = variable().ToString();
                }
            };
        }

        protected void BindCommonFields(LineEdit brushSize, LineEdit density, LineEdit brushStrength)
        {
	        BrushSizeField = brushSize;

	        BindFloatField(brushSize, () => BrushRadius, v => 
		        {
			        BrushRadius = v;
			        UpdateBrushRadius();
		        }
	        );

	        BindFloatField(density, () => Density, v =>
		        {
			        Density = Mathf.Max(v, MinDensity);
			        density.Text = Density.ToString();
		        }
	        );

	        BindFloatField(brushStrength, () => BrushStrength, v => BrushStrength = v);
        }

        protected List<Vector2> SamplePositions(Random random)
        {
            return UniformPoissonDiskSampler.PoissonDiscSamplingAlgorithm(new Vector2(0, 0), new Vector2(BrushRadius * 2, BrushRadius * 2), min: Density)
            .OrderBy(_ => random.Next())
            .Take((int)BrushStrength)
            .ToList();
        }

        protected void UpdateBrushRadius()
        {
	        if (BrushObject?.Mesh is not CylinderMesh brush) return;
			brush.BottomRadius = BrushRadius;
            brush.TopRadius = BrushRadius;
            if (BrushSizeField != null)
            {
	            BrushSizeField.Text = BrushRadius.ToString();
            }
        }

        protected void MoveBrush()
        {
            var camera = GetViewport().GetCamera3D() as EditorCamera;
            if (camera == null) return;
            var raycast = camera.MouseRay();
            if (raycast.Count == 0) return;
            BrushObject.Position = (Vector3)raycast["position"];
        }

        protected MeshInstance3D CreateBrushArea()
        {
            var brush = new MeshInstance3D
            {
                Visible = false,
                MaterialOverride = GD.Load<Material>(
                    "res://StormworksMaterials/Wireframe.tres"
                ),
                Mesh = new CylinderMesh
                {
                    BottomRadius = BrushRadius,
                    TopRadius = BrushRadius,
                    Height = 100,
                    CapTop = false,
                    CapBottom = false,
                    RadialSegments = 12
                }
            };

            AddChild(brush);
            return brush;
        }

        protected Godot.Collections.Dictionary? ShootDownwardRay(Vector3 origin)
        {
	        var camera = GetViewport().GetCamera3D() as EditorCamera;
	        var space = GetWorld3D().DirectSpaceState;

	        var query = new PhysicsRayQueryParameters3D
	        {
		        From = origin,
		        To = origin + new Vector3(0, -origin.Y - 1000, 0)
	        };

	        var exclude = new Godot.Collections.Array<Rid>();

	        for (int i = 0; i < 32; i++)
	        {
		        query.Exclude = exclude;

		        var result = space.IntersectRay(query);

		        if (result.Count == 0) return null;

		        if (!camera.IsHiddenTarget((Node)result["collider"], false))
		        {
			        return result;
		        }

		        exclude.Add((Rid)result["rid"]);
	        }

	        return null;
        }

        public override void _Process(double delta)
        {
            if (!Active)
                return;

            timeLast += (float)delta;

            if (unhandledMouse &&
                Input.IsActionPressed("mouse_left") &&
                timeLast >= 0.09f / Mathf.Clamp(BrushStrength, 0.1f, 30f))
            {
                UseTool();
                timeLast = 0f;
            }
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (@event is InputEventMouseMotion)
                MoveBrush();

            if (@event is InputEventMouseButton btn &&
                btn.ButtonIndex == MouseButton.Left)
            {
                unhandledMouse = btn.Pressed;
            }

            if (Input.IsActionJustPressed("brush_incr"))
            {
	            BrushRadius += 5;
	            UpdateBrushRadius();
	            
            }
            else if (Input.IsActionJustPressed("brush_decr"))
            {
	            BrushRadius -= 5;
	            UpdateBrushRadius();
			}
        }

        public void SelectTool()
        {
            Active = true;
            BrushObject.Visible = true;
            FetchToolWindow();
        }

        public void DeselectTool()
        {
            Active = false;
            BrushObject.Visible = false;
            CloseToolWindow();
        }

        public void FetchToolWindow()
        {
            ToolWindow.Visible = true;
        }

        public void CloseToolWindow()
        {
            ToolWindow.Visible = false;
        }
    }
}
