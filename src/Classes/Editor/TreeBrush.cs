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
            EraseButton.Text = "Erase";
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



        }
    }
}
