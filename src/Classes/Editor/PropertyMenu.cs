using Godot;
using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
    /// <summary>
    /// Basic tree for all selectable elements.
    /// </summary>
    [GlobalClass]
    public partial class PropertyMenu : Tree
    {
        Node3D Selected { get; set; }
        public override void _Ready()
        {
            Columns = 2;
            Name = "PropertyMenu";
            Visible = true;
            var root = CreateItem();
            root.SetText(0,"Transform");
            root.SetSelectable(1, false);

            var positionElement = root.CreateChild(0);
            var rotationElement = root.CreateChild(1);

            positionElement.SetText(0, "Position");
            positionElement.SetSelectable(1, false);

            rotationElement.SetText(0, "Rotation");
            rotationElement.SetSelectable(1, false);

            String[] componentElementNames = { "X", "Y", "Z" };

            for (int i = 0; i < 3; i++)
            {
                string componentElementName = componentElementNames[i];

                GD.Print(componentElementName);
                var positionComponentElement = positionElement.CreateChild();
                positionComponentElement.SetText(0, componentElementName);
                positionComponentElement.SetText(1, "0");
                positionComponentElement.SetSelectable(0, false);
                positionComponentElement.SetEditable(1, true);
                

                var rotationComponentElement = rotationElement.CreateChild();
                rotationComponentElement.SetText(0, componentElementName);
                rotationComponentElement.SetText(1, "0");
                rotationComponentElement.SetSelectable(0, false);
                rotationComponentElement.SetEditable(1, true);

            }
            Connect(SignalName.ItemEdited, Callable.From(() => HandleItemListEdit()));
        }
        public override void _ExitTree()
        {
            IPropertyMenu selected = Selected as IPropertyMenu;
            selected.LocalTransformChanged -= HandleLocalTransformUpdate;
        }
        public void SetSelected(Node3D selectedObject)
        {
            GD.Print(selectedObject.Name);
            if (Selected != null)
            {
                //Remove previous handler and specific root.
                var root = GetRoot();
                var specificRoot = root.GetChild(1);
                root.RemoveChild(specificRoot);
                IPropertyMenu previousSelected = Selected as IPropertyMenu;
                previousSelected.LocalTransformChanged -= HandleLocalTransformUpdate;
            }
            if (selectedObject is IPropertyMenu selected)
            {
                GD.Print(selectedObject.Name);
                selected.LocalTransformChanged += HandleLocalTransformUpdate;
                Selected = selectedObject;
                UpdateBaseProperties(); //Update the tree with new selected object.
                //Update object specific properties
                TreeItem root = GetRoot();
                TreeItem specificRoot = root.CreateChild();
                selected.GetPropertyTree(specificRoot);
            }
            else
            {
                throw new ArgumentException("Selected object is not an IPropertyMenu");
            }
        }
        private void UpdateBaseProperties()
        {
            var root = GetRoot();

            var positionElement = root.GetChild(0);
            var rotationElement = root.GetChild(1);

            Vector3 euler = Selected.Transform.Basis.GetEuler();
            
            for (int i = 0; i < 3; i++)
            {
                var positionComponentElement = positionElement.GetChild(i);
                positionComponentElement.SetText(1, $"{Selected.Position[i]}");

                var rotationComponentElement = rotationElement.GetChild(i);
                rotationComponentElement.SetText(1, $"{euler[i] * 180f / float.Pi}");
            }
        }
        private void HandlePositionItemListEdited(TreeItem editedItem)
        {
            int componentIndex = editedItem.GetIndex();
            string newPositionString = editedItem.GetText(1);
            float newPositionComponent;
            bool parseResult = float.TryParse(newPositionString,out newPositionComponent);
            if (!parseResult)   
            {
                return;
            }
            Transform3D newPosition = Selected.Transform;
            newPosition.Origin[componentIndex] = newPositionComponent;
            Selected.Transform = newPosition;
        }
        private void HandleRotationItemListEdited(TreeItem editedItem)
        {

        }
        private void HandleItemListEdit()
        {
            TreeItem editedItem = GetEdited();
            if (editedItem.GetParent().GetIndex() == 0)
            {
                //Positions
                HandlePositionItemListEdited(editedItem);
            }
            else
            {
                HandleRotationItemListEdited(editedItem);
                //Rotations
            }
        }
        private void HandleLocalTransformUpdate(object sender, EventArgs _e)
        {
            if (sender != Selected) {
                return;
            }
            UpdateBaseProperties();
        }
    }
}
