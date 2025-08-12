using Godot;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallet.src.Abstract;
namespace Mallet.src.Classes.Editor
{

    [GlobalClass]
    public partial class TreeBrush : Node3D, IEditorTool
    {
        public enum TreeToolState
        {
            Add,
            Erase
        }
        public TreeToolState ModeSelected;
        public float BrushRadius { get; set; }
        public MeshInstance3D BrushObject {  get; set; }
        public MultiMeshInstance3D TargetTrees { get; set; }
        public void ReadFromToolMenu()
        {
            throw new NotImplementedException();
        }

        public void UpdateToolMenu(PanelContainer ToolConfig)
        {
            Vector2 MinimumSize = new Vector2(100,30);
            ToolConfig.GetNode<Label>("tooltitle").Text = "Tool In Use: Tree Brush";
            VBoxContainer LabelContainer = ToolConfig.GetNode<VBoxContainer>("LabelContainer");
            HBoxContainer Buttons = new();
            Buttons.Alignment = BoxContainer.AlignmentMode.Center;
            Button AddButton = new Button();
            Button EraseButton = new Button();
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

            Label DensityLabel = new Label();
            DensityLabel.Text = "Tree Density";
            LabelContainer.AddChild(DensityLabel);

            LineEdit DensityEdit = new LineEdit();
            LabelContainer.AddChild(DensityEdit);

            DensityEdit.CustomMinimumSize = MinimumSize;




            Label MinLabel = new Label();
            MinLabel.Text = "Min Tree Height";
            LabelContainer.AddChild(MinLabel);


            LineEdit MinEdit = new LineEdit();
            LabelContainer.AddChild(MinEdit);
            MinEdit.CustomMinimumSize = MinimumSize;

            Label MaxLabel = new Label();
            MaxLabel.Text = "Max Tree Height";
            LabelContainer.AddChild(MaxLabel);


            LineEdit MaxEdit = new LineEdit();
            LabelContainer.AddChild(MaxEdit);
            MaxEdit.CustomMinimumSize = MinimumSize;


            Label SizeLabel = new Label();
            SizeLabel.Text = "Brush Size";
            LabelContainer.AddChild(SizeLabel);

            LineEdit SizeEdit = new LineEdit();
            LabelContainer.AddChild(SizeEdit);
            SizeEdit.CustomMinimumSize = MinimumSize;
            SizeEdit.TextSubmitted += SizeChanged;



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
        public void RunToolFunction()
        {
            switch (ModeSelected)
            {
                case TreeToolState.Erase:
                    EraseTrees();
                    return;
                case TreeToolState.Add:
                    return;
            }
        }

        public void EraseTrees()
        {
            if (TargetTrees == null)
            {
                return;
            }

            var ZERO_TRANSFORM = Transform3D.Identity.Scaled(Vector3.Zero);

            MultiMesh TargetMesh = TargetTrees.Multimesh;
            for (int instance = 1; instance < TargetMesh.InstanceCount; instance++)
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
    }
}
    