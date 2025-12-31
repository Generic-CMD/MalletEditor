using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Net.WebSockets;
using Godot;
using Mallet.src.Abstract;


namespace Mallet.src.Classes.Editor
{

    [GlobalClass]
    public partial class TreeBrush : Node3D, IEditorTool
    {		
        public enum TreeToolState
        {
            Add,
            Erase,
            None
        }
        public TreeToolState ModeSelected;
        public float BrushRadius { get; set; } = 1f;
        public float TreeDensity { get; set; } = 12f;
        public float TreeMinimumSize { get; set; } = 0.8f;
        public float TreeMaximumSize { get; set; } = 1.3f;
        public float MaxDepth { get; set; } = 1f;
		[Export] private PanelContainer RightScreen;

		public bool Active { get; set; }

		public PanelContainer ToolWindow { get; private set; }
		public MeshInstance3D BrushObject {get; set; }
		private Window ConfigWindow { get; set; }
        public MultiMeshInstance3D TargetTrees { get; set; }
        private int attempts = 0;

		public override void _Ready()
		{
			BrushObject = CreateBrushArea();
		}   

        public void FetchToolWindow()
        {
			var window = GD.Load<PackedScene>("res://src/GodotScenes/ToolWindows/Tree.tscn").Instantiate();
			ToolWindow = window as PanelContainer;
			RightScreen.AddChild(ToolWindow);

			TreeConfig config = window as TreeConfig;

			config.BrushSize.TextSubmitted += (string text) => BrushRadius = text.ToFloat();
			config.Strength.TextSubmitted += (string text) => MaxDepth = text.ToFloat();
			config.Density.TextSubmitted += (string text) => TreeDensity = text.ToFloat();
			config.MinHeight.TextSubmitted += (string text) => TreeMinimumSize = text.ToFloat();
			config.MaxHeight.TextSubmitted += (string text) => TreeMaximumSize = text.ToFloat();

			config.AddTrees.Pressed += () => ModeSelected = TreeToolState.Add;
			config.EraseTrees.Pressed += () => ModeSelected = TreeToolState.Erase;

		}

		public void CloseToolWindow()
		{
			RightScreen.RemoveChild(ToolWindow);
			ToolWindow.QueueFree();
		}
		private float timeLast = 0f;
		public override void _Process(double delta)
		{
			timeLast += (float)delta;
			var brush = BrushObject.Mesh as CylinderMesh;
			brush.BottomRadius = BrushRadius;
			brush.TopRadius = BrushRadius; // TODO: only run this when brushsize text is submitted

			if (Input.IsActionPressed("mouse_left") && timeLast >= 0.007)
			{
				if (!Active) return;
				UseTool();
				timeLast = 0f;
			}
		}
		public override void _UnhandledInput(InputEvent @event)
		{
			if (@event is InputEventMouseMotion)
			{ 
				MoveBrushArea();
			} 
		}
        public void MoveBrushArea()
        {
            var camera = GetViewport().GetCamera3D() as EditorCamera;
            var raycast = camera.MouseRay();
            if (raycast.Count == 0) return;
            BrushObject.Position = (Vector3)raycast["position"];
            Node3D Collider = (Node3D)raycast["collider"];
			var IntermediateTreeObject = Collider.GetParent().GetParent().GetNodeOrNull<MultiMeshInstance3D>("TileTrees"); //HACK: once the static to extract the closest tile to the cursor is done (generic) there will be a much cleaner way to find the multimesh.
            if (IntermediateTreeObject != null)
            {
                TargetTrees = IntermediateTreeObject;
            }
        }
        public MeshInstance3D CreateBrushArea()
		{
			MeshInstance3D MeshInstance = new();
			MeshInstance.Visible = false;

			MeshInstance.MaterialOverride = GD.Load<Material>("res://StormworksMaterials/Wireframe.tres");
			MeshInstance.Mesh = new CylinderMesh()
			{
				BottomRadius = BrushRadius,
				TopRadius = BrushRadius,
				Height = 100,
				CapTop = false,
				CapBottom = false,
				RadialSegments = 12,
			};
            BrushObject = MeshInstance;
            AddChild(MeshInstance);
            return MeshInstance;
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
        public void UseTool()
        {
            if (TargetTrees == null)
            {
                return; //TODO: maybe a window
            }

            switch (ModeSelected)
            {
                case TreeToolState.Erase:
                    EraseTrees();
                    return;
                case TreeToolState.Add:
                    AddTrees();
                    return;
            }
        }
		public void AddTrees()
		{
			var brushCenter = new Vector2(BrushObject.GlobalPosition.X,BrushObject.GlobalPosition.Z);
			var area = (float)(Math.PI * Math.Pow(BrushRadius, 2));
			var points = UniformPoissonDiskSampler.PoissonDiscSamplingAlgorithm(new Vector2(0, 0), new Vector2(BrushRadius*2, BrushRadius*2),min: area/TreeDensity);

			var random = new Random();

			var currentMultiMesh = TargetTrees.Multimesh;
			var instanceCount = currentMultiMesh.InstanceCount;
			
			var newInstances = new List<Transform3D>();
			// i need to store the old instances because for some reason, godot clears the entire multimesh whenever instances change
			for (int i = 0; i < instanceCount; i++)
			{
				newInstances.Add(currentMultiMesh.GetInstanceTransform(i));	
			}

			foreach (var point in points)
			{
				var centered = point - new Vector2(BrushRadius, BrushRadius);
				//density
				if (newInstances.Any(instance =>
				{
					var globalP = new Vector2(brushCenter.X + centered.X, brushCenter.Y + centered.Y);
					var globalOld = TargetTrees.ToGlobal(instance.Origin);
					return globalP.DistanceTo(new Vector2(globalOld.X, globalOld.Z)) < TreeDensity || globalP.DistanceTo(brushCenter) >= BrushRadius;
				}))
				{
					GD.Print("Trees close");
					continue;
				}
				GD.Print("Trees not close");
				var brushCastPoint = new Vector3(brushCenter.X+ centered.X, 10000, brushCenter.Y+ centered.Y);

				var doubleRandom = random.NextDouble();
				float randomDepth = (float)(0.1 + (doubleRandom * (MaxDepth - 0.1)));

				Vector3 localCast = TargetTrees.ToLocal(ShootDownwardRay(brushCastPoint));
				localCast += new Vector3(0, -randomDepth, 0);
				if (localCast == Vector3.Zero)
				{
					points.Remove(point);
					continue;
				}
				//gotta do some wack shit here because c# doesnt let you generate a random float between two values..?


				doubleRandom = random.NextDouble();
				float randomSize = (float)(TreeMinimumSize + (doubleRandom * (TreeMaximumSize - TreeMinimumSize)));


				var scaledBasis = Basis.Identity.Scaled(new Vector3(randomSize, randomSize, randomSize));

				var transform = new Transform3D(scaledBasis,localCast);

				newInstances.Add(transform);
			}

			//repopulate old trees
			currentMultiMesh.InstanceCount = newInstances.Count;

			for (int i = 0; i < newInstances.Count; i++)
			{
				//GD.Print($"New instance transform {newInstances[i]}");
				currentMultiMesh.SetInstanceTransform(i, newInstances[i]);
			}
		}

		public void EraseTrees()
        {
			 
            var zero = Transform3D.Identity.Scaled(Vector3.Zero);

            MultiMesh TargetMesh = TargetTrees.Multimesh;
            for (int instance = 0; instance < TargetMesh.InstanceCount; instance++)
            {
                Vector3 ThisInstanceTransform = TargetTrees.ToGlobal(TargetMesh.GetInstanceTransform(instance).Origin);

                Vector3 InstanceFlattenedTransform = new Vector3(ThisInstanceTransform.X, 0, ThisInstanceTransform.Z);
                Vector3 BrushFlattenedTransform = new Vector3(BrushObject.GlobalPosition.X, 0, BrushObject.GlobalPosition.Z);

                if (InstanceFlattenedTransform.DistanceTo(BrushFlattenedTransform) <= BrushRadius)
                {
                    GD.Print("Brush Has Point");
                    TargetMesh.SetInstanceTransform(instance, zero);
                }
            }
        }
        private Vector3 RandomPointInRadius(float radius)
        {
            float angle = (float)(GD.Randf() * Mathf.Tau);
            float distance = radius * Mathf.Sqrt(GD.Randf());
            return new Vector3(Mathf.Cos(angle) * distance, 100, Mathf.Sin(angle) * distance) + BrushObject.GlobalPosition;
        }
        private Vector3 ShootDownwardRay(Vector3 origin)
        {
            RayCast3D RayNode = new RayCast3D();
            AddChild(RayNode);

            RayNode.GlobalPosition = origin;
            RayNode.TargetPosition = new Vector3(0,-origin.Y-1000,0);

            RayNode.ForceRaycastUpdate();
            var point = RayNode.GetCollisionPoint();

            RemoveChild(RayNode);
            RayNode.QueueFree();

            return point;
        }
    }
}
    
