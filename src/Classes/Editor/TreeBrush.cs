using System;
using System.Collections.Generic;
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
        public float BrushStrength { get; set; } = 1f;

		public bool Active { get; set; }

		public Window ToolWindow { get; private set; }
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
			ToolWindow = window as Window;
			var root = GetTree().Root;
			root.AddChild(window);

			TreeConfig config = window as TreeConfig;

			config.BrushSize.TextSubmitted += (string text) => BrushRadius = text.ToFloat();
			config.Strength.TextSubmitted += (string text) => BrushStrength = text.ToFloat();
			config.Density.TextSubmitted += (string text) => TreeDensity = text.ToFloat();
			config.MinHeight.TextSubmitted += (string text) => TreeMinimumSize = text.ToFloat();
			config.MaxHeight.TextSubmitted += (string text) => TreeMaximumSize = text.ToFloat();

			config.AddTrees.Pressed += () => ModeSelected = TreeToolState.Add;
			config.EraseTrees.Pressed += () => ModeSelected = TreeToolState.Erase;
		}

		public void CloseToolWindow()
		{
			var root = GetTree().Root;
			root.RemoveChild(ToolWindow);
			ToolWindow.QueueFree();
		}
		public override void _UnhandledInput(InputEvent @event)
		{
			var brush = BrushObject.Mesh as CylinderMesh;
			brush.BottomRadius = BrushRadius;
			brush.TopRadius = BrushRadius;
			if (@event is not InputEventMouseMotion)
			{
				return;
			}
			else
			{
				MoveBrushArea();
			} 
			

			if (@event.IsActionPressed("mouse_left"))
			{
				if (Active)
				{
					ToolActive();
				}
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
            MeshInstance.MaterialOverride = GD.Load<Material>("res://StormworksMaterials/Wireframe.tres");
            MeshInstance.Mesh = new CylinderMesh()
            {
                BottomRadius = BrushRadius,
                TopRadius = BrushRadius,
                Height = 100,
                CapTop = false,
                CapBottom = false,  
                RadialSegments = 12,
                Rings = 2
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
			var Random = new Random();
			MultiMesh TargetMesh = TargetTrees.Multimesh;
            Vector3 BrushFlattenedTransform = new Vector3(BrushObject.GlobalPosition.X, 0, BrushObject.GlobalPosition.Z);
            List<Vector3> CollidingTransforms = new List<Vector3>();
            Dictionary<int, Transform3D> OldTrees = new Dictionary<int, Transform3D>();
            Basis EmptyBasis = Basis.Identity;


            //this is impprtant, since I do not want trees spawning in eachother
            for (int instance = 0; instance < TargetMesh.InstanceCount; instance++)
            {
                Vector3 ThisInstanceTransform = TargetTrees.ToGlobal(TargetMesh.GetInstanceTransform(instance).Origin);
                Vector3 InstanceFlattenedTransform = new Vector3(ThisInstanceTransform.X, 0, ThisInstanceTransform.Z);

                OldTrees[instance] = TargetMesh.GetInstanceTransform(instance);

                if (InstanceFlattenedTransform.DistanceTo(BrushFlattenedTransform) <= BrushRadius)
                {
                    CollidingTransforms.Add(InstanceFlattenedTransform);
                }

            }
            
            TargetMesh.InstanceCount += 1;
            foreach (KeyValuePair<int,Transform3D> kvp in OldTrees)
            {
                TargetMesh.SetInstanceTransform(kvp.Key, kvp.Value);
            }
    
            RedoPointGeneration:
                Vector3 RandomPoint = RandomPointInRadius(BrushRadius);
                Vector3 FlattenedRandomPoint = new Vector3(RandomPoint.X,0, RandomPoint.Z);

                foreach (Vector3 FlattenedInstance in CollidingTransforms)
                {
                    var deviation = Random.Next(-15, 15) / 5;
                    var randomDensity = TreeDensity + deviation;
                    if (FlattenedRandomPoint.DistanceTo(FlattenedInstance) < randomDensity)
                    {
                        attempts += 1;
                        GD.Print(attempts);
                        if (attempts >= EstimatedMaxTrees())
                        {
                            GD.Print("More Attempts!");
                            attempts = 0;
                            return;
                        }
                        else
                        {
                            goto RedoPointGeneration;
                        }
                    }
                }

                Vector3 CastedPoint = ShootDownwardRay(new Vector3(RandomPoint.X,10000,RandomPoint.Z));
                Vector3 LocalizedPoint = TargetTrees.ToLocal(CastedPoint);
                LocalizedPoint = new Vector3(LocalizedPoint.X, LocalizedPoint.Y-0.2f, LocalizedPoint.Z);

                if (CastedPoint != Vector3.Zero)
                {
                    var randomSize = Random.NextSingle() * (TreeMaximumSize - TreeMinimumSize) + TreeMinimumSize;
                    TargetMesh.SetInstanceTransform(TargetMesh.InstanceCount-1, new Transform3D(EmptyBasis, LocalizedPoint).ScaledLocal(Vector3.One * randomSize));
                }
            TargetTrees.Multimesh = TargetMesh;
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
            TargetTrees.Multimesh = TargetMesh;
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
        private int EstimatedMaxTrees()
        {
            var area = (float)(Math.PI * Math.Pow(BrushRadius,2));
            return (int)(area / Math.Pow(TreeDensity,2));
        }
    }
}
    
