using Godot;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallet.src.Abstract;
using System.Data;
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
        public float BrushRadius { get; set; } = 1f;
        public float TreeDensity { get; set; } = 12f;
        public float TreeMinimumSize { get; set; } = 0.8f;
        public float TreeMaximumSize { get; set; } = 1.3f;
        public float BrushStrength { get; set; } = 1f;
        public MeshInstance3D BrushObject {  get; set; }
        public MultiMeshInstance3D TargetTrees { get; set; }
        private int attempts = 0;
        public void ReadFromToolMenu()
        {
            throw new NotImplementedException();
        }
        public override void _Ready()
        {
            Random = new Random();
        }

        public void UpdateToolMenu(PanelContainer ToolConfig)
        {
            ModeSelected = TreeToolState.None;
            Vector2 MinimumSize = new Vector2(100,30);
            ToolConfig.GetNode<Label>("tooltitle").Text = "Tool In Use: Tree Brush";
            VBoxContainer LabelContainer = ToolConfig.GetNode<VBoxContainer>("LabelContainer");
            HBoxContainer Buttons = new();
            Buttons.Alignment = BoxContainer.AlignmentMode.Center;
            ButtonGroup BGroup = new ButtonGroup();
            Button AddButton = new Button();
            Button EraseButton = new Button();
            AddButton.ButtonGroup = BGroup;
            EraseButton.ButtonGroup = BGroup;
            AddButton.Text = "Add";
            AddButton.ToggleMode = true;
            AddButton.Toggled += AddToggle;


            EraseButton.Text = "Erase";
            EraseButton.ToggleMode = true;
            EraseButton.Toggled += EraseToggle;

            ToolConfig.Visible = true;
            Buttons.AddChild(AddButton);
            Buttons.AddChild(EraseButton);

            LabelContainer.AddChild(Buttons);


            Label StrengthLabel = new Label();
            StrengthLabel.Text = "Strength";
            StrengthLabel.TooltipText = "Defines how many trees are placed per brushstroke";
            LabelContainer.AddChild(StrengthLabel);


            LineEdit StrengthEdit = new LineEdit();
            LabelContainer.AddChild(StrengthEdit);
            StrengthEdit.Text = "1";
            StrengthEdit.TooltipText = "Defines how many trees are placed per brushstroke";
            StrengthEdit.CustomMinimumSize = MinimumSize;
            StrengthEdit.TextSubmitted += StrengthChanged;

            Label DensityLabel = new Label();
            DensityLabel.Text = "Tree Density (Minimum distance between trees)";
            LabelContainer.AddChild(DensityLabel);


            LineEdit DensityEdit = new LineEdit();
            LabelContainer.AddChild(DensityEdit);
            DensityEdit.Text = "12";
            DensityEdit.CustomMinimumSize = MinimumSize;
            DensityEdit.TextSubmitted += DensityChanged;



            Label MinLabel = new Label();
            MinLabel.Text = "Min Tree Height";
            LabelContainer.AddChild(MinLabel);


            LineEdit MinEdit = new LineEdit();
            LabelContainer.AddChild(MinEdit);
            MinEdit.CustomMinimumSize = MinimumSize;
            MinEdit.Text = "0.8";
            MinEdit.TextSubmitted += MinChanged;

            Label MaxLabel = new Label();
            MaxLabel.Text = "Max Tree Height";
            LabelContainer.AddChild(MaxLabel);


            LineEdit MaxEdit = new LineEdit();
            LabelContainer.AddChild(MaxEdit);
            MaxEdit.CustomMinimumSize = MinimumSize;
            MaxEdit.Text = "1.3";
            MaxEdit.TextSubmitted += MaxChanged;


            Label SizeLabel = new Label();
            SizeLabel.Text = "Brush Size";
            LabelContainer.AddChild(SizeLabel);


            LineEdit SizeEdit = new LineEdit();
            LabelContainer.AddChild(SizeEdit);
            SizeEdit.CustomMinimumSize = MinimumSize;
            SizeEdit.TextSubmitted += SizeChanged;
            SizeEdit.Text = "1";


        }

        public void CloseToolMenu(PanelContainer ToolConfig)
        {
            var LabelContainer = ToolConfig.GetNode("LabelContainer");
            var Children = LabelContainer.GetChildren();
            foreach (var child in Children)
            {
                LabelContainer.RemoveChild(child);
                child.QueueFree();
            }
            ToolConfig.Visible = false;

        }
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

        private int tickCounter = 0;
        public void RunToolFunction()
        {
            tickCounter++;

            if (tickCounter % 2 != 0)
            {
                return;
            }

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
            GD.Print($"Max trees {(int)(area / Math.Pow(TreeDensity, 2))}");
            return (int)(area / Math.Pow(TreeDensity,2));
            
        }
    }
}
    