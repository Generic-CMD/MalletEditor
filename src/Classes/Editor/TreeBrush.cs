    using Godot;
using System;
using System.Collections.Generic;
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
        private Random Random;
        public TreeToolState ModeSelected;

        private Control TreeUI; 
        public float BrushRadius { get; set; } = 1f;
        public float TreeDensity { get; set; } = 12f;
        public float TreeMinimumSize { get; set; } = 0.8f;
        public float TreeMaximumSize { get; set; } = 1.3f;
        public float BrushStrength { get; set; } = 1f;
        public MeshInstance3D BrushObject {  get; set; }
        public MultiMeshInstance3D TargetTrees { get; set; }
        private int attempts = 0;

        public void FetchToolMenu()
        {
            var root = GetNode("/root/Root/ToolContainer/TreeConfig/");
            GD.Print(root);
            TreeUI = (Control)root;
            var settings = root.GetNode("settings");

            Button add = settings.GetNode<Button>("buttons/add");
            add.Toggled += AddToggle;

            Button erase = settings.GetNode<Button>("buttons/erase");
            erase.Toggled += EraseToggle;
       
            LineEdit strength = settings.GetNode<LineEdit>("strength/Edit");
            strength.TextSubmitted += StrengthChanged;

            LineEdit density = settings.GetNode<LineEdit>("density/Edit");
            density.TextSubmitted += DensityChanged;

            LineEdit min = settings.GetNode<LineEdit>("min/Edit");
            min.TextSubmitted += MinChanged;

            LineEdit max = settings.GetNode<LineEdit>("max/Edit");
            max.TextSubmitted += MaxChanged;

            LineEdit size = settings.GetNode<LineEdit>("size/Edit");
            size.TextSubmitted += SizeChanged;
        }
        public override void _Ready()
        {
            Random = new Random();
            FetchToolMenu();
        }


        #region ToolMenuActions
        private void StrengthChanged(string newText)
        {
            BrushStrength = float.Parse(newText);
        }
        private void MinChanged(string newText)
        {
            TreeMinimumSize = float.Parse(newText);
        }
        private void MaxChanged(string newText)
        {
            TreeMaximumSize = float.Parse(newText);
        }
        private void DensityChanged(string newText)
        {
            TreeDensity = float.Parse(newText);
        }
        private void EraseToggle(bool toggledOn)
        {
            if (toggledOn)
            {
                ModeSelected = TreeToolState.Erase;
            }
        }
        private void AddToggle(bool toggledOn)
        {
            if (toggledOn)
            {
                ModeSelected = TreeToolState.Add;
            }
        }
        private void SizeChanged(string newText)
        {
            BrushRadius = float.Parse(newText);
            CylinderMesh BrushMesh = BrushObject.Mesh as CylinderMesh;
            BrushMesh.BottomRadius = BrushRadius;   
            BrushMesh.TopRadius = BrushRadius;
        }
        #endregion
        public void MoveBrushArea()
        {
            var camera = GetViewport().GetCamera3D() as EditorCamera;
            var raycast = camera.MouseRay();
            if (raycast.Count == 0)
            {
                return;
            }
            BrushObject.Position = (Vector3)raycast["position"];
            Node3D Collider = (Node3D)raycast["collider"];
            var IntermediateTreeObject = Collider.GetParent().GetParent()?.GetNode<MultiMeshInstance3D>("TileTrees") ?? null;
            if (IntermediateTreeObject != null)
            {
                TargetTrees = IntermediateTreeObject;
            }
        }
        public bool ToolIsActive = false;
        public override void _UnhandledInput(InputEvent @event)
        {
            if (Input.IsActionPressed("mouse_left"))
            {
                if (ToolIsActive)
                {
                    ToolActive();
                }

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
        public override void _Process(double delta)
        {
            if (ToolIsActive)
            {
                MoveBrushArea();
            }
        }
        public void CloseToolMenu()
        {
            TreeUI.Visible = false;
            DestroyBrushArea();
            ToolIsActive = false;
        }
        public void DestroyBrushArea()
        {
            BrushObject.QueueFree();
            BrushObject = null; 
        }
        public void ToolActive()
        {
            TreeUI.Visible = true;
            ToolIsActive = true;
            if (TargetTrees == null)
            {
                return;
            }
            switch (ModeSelected)
            {
                case TreeToolState.Erase:
                    EraseTrees();
                    return;
                case TreeToolState.Add:
                    for (int i = 0; i <= BrushStrength; i++)
                    {
                        AddTrees();
                    }
                    return;
            }
        }
        public void AddTrees()
        {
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
                Vector3 RandomPoint = RandomPointInRadius3D(BrushRadius);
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

            var ZERO_TRANSFORM = Transform3D.Identity.Scaled(Vector3.Zero);

            MultiMesh TargetMesh = TargetTrees.Multimesh;
            for (int instance = 0; instance < TargetMesh.InstanceCount; instance++)
            {

                
                Vector3 ThisInstanceTransform = TargetTrees.ToGlobal(TargetMesh.GetInstanceTransform(instance).Origin);

                Vector3 InstanceFlattenedTransform = new Vector3(ThisInstanceTransform.X, 0, ThisInstanceTransform.Z);
                Vector3 BrushFlattenedTransform = new Vector3(BrushObject.GlobalPosition.X, 0, BrushObject.GlobalPosition.Z);

                if (InstanceFlattenedTransform.DistanceTo(BrushFlattenedTransform) <= BrushRadius)
                {
                    GD.Print("Brush Has Point");
                    TargetMesh.SetInstanceTransform(instance, ZERO_TRANSFORM);
                }
            }
            TargetTrees.Multimesh = TargetMesh;
        }
        private Vector3 RandomPointInRadius3D(float radius)
        {
            float angle = (float)(GD.Randf() * Mathf.Tau);
            float distance = radius * Mathf.Sqrt(GD.Randf());
            return new Vector3(Mathf.Cos(angle) * distance, 100, Mathf.Sin(angle) * distance) + BrushObject.GlobalPosition;
        }
        private Vector3 ShootDownwardRay(Vector3 origin)
        {
            RayCast3D RayNode = new RayCast3D();
            AddChild(RayNode);
            GD.Print("Added Raynode as Child");
          
            RayNode.GlobalPosition = origin;
            RayNode.TargetPosition = new Vector3(0,-origin.Y-1000,0);
            GD.Print($"Test Position Print {RayNode.GetCollisionPoint()}");
            RayNode.ForceRaycastUpdate();
            var point = RayNode.GetCollisionPoint();
            RemoveChild(RayNode);
            RayNode.QueueFree();
            GD.Print($"Collision at point {point}");
            return point;
        }
        private int EstimatedMaxTrees()
        {
            var area = (float)(Math.PI * Math.Pow(BrushRadius,2));
            return (int)(area / Math.Pow(TreeDensity,2));
            
        }
    }
}
    
