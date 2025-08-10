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
		List<Node3D> Selected { get; } = new List<Node3D>();
		//currently only supports multiple edit of positions and rotations
		//I will go back and add multiple edit for properties if they are the same type MAYBE
		//doesnt seem that useful though.
		private bool MultipleEdit = false;
		public override void _Ready()
		{
			Columns = 2;
			Name = "PropertyMenu";
			Visible = false;
			var root = CreateItem();
			root.SetText(0,"Properties");
			root.SetSelectable(1, false);

			var basePropertiesRoot = root.CreateChild();
			basePropertiesRoot.SetText(0,"Base Properties");

			var positionElement = basePropertiesRoot.CreateChild(0);
			var rotationElement = basePropertiesRoot.CreateChild(1);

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
			ISelectable selected = Selected as ISelectable;
			selected.LocalTransformChanged -= HandleLocalTransformUpdate;
		}
		private void ClearPreviousSelected()
		{
			var root = GetRoot();
			var specificRoot = root.GetChild(1);
			GD.Print($"Specific root is {specificRoot}");
			root.RemoveChild(specificRoot);
			ISelectable previousSelected = Selected as ISelectable;
			previousSelected.LocalTransformChanged -= HandleLocalTransformUpdate;
		}
		public void Select(Node3D selectedObject)
		{
			Visible = true;
			if (selectedObject is ISelectable selected)
			{
				//TODO: EVENT HANDLER DETACHING
				GD.Print(selectedObject.Name);
				if (!MultipleEdit)
				{
                    selected.LocalTransformChanged += HandleLocalTransformUpdate;
                }
				Selected.Add(selectedObject);
                if (Selected.Count > 1)
				{
					MultipleEdit = true;
				}
				else
				{
                    //Update object specific properties
                    TreeItem root = GetRoot();
                    TreeItem specificRoot = root.CreateChild(1);
                    selected.GetPropertyTree(specificRoot);
                }
                UpdateBaseProperties(); //Update the tree with new selected object.

            }
			else
			{
				throw new ArgumentException("Selected object is not an ISelectable");
			}
		}
		public void Deselect()
		{
			
			ClearPreviousSelected();
		}
		private void UpdateBaseProperties()
		{
			var root = GetRoot();

			var basePropertiesRoot = root.GetChild(0);
			var positionElement = basePropertiesRoot.GetChild(0);
			var rotationElement = basePropertiesRoot.GetChild(1);
			if (MultipleEdit) {


                for (int i = 0; i < 3; i++)
                {
                    var positionComponentElement = positionElement.GetChild(i);
                    positionComponentElement.SetText(1, $"Multiple Edit");

                    var rotationComponentElement = rotationElement.GetChild(i);
                    rotationComponentElement.SetText(1, $"Multiple Edit");
                }
			}
			else
			{
                Node3D selectedObject = Selected[0];
                Vector3 euler = selectedObject.Transform.Basis.GetEuler();
                for (int i = 0; i < 3; i++)
                {
                    var positionComponentElement = positionElement.GetChild(i);
                    positionComponentElement.SetText(1, $"{selectedObject.Position[i]}");

                    var rotationComponentElement = rotationElement.GetChild(i);
                    rotationComponentElement.SetText(1, $"{euler[i] * 180f / float.Pi}");
                }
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
			foreach (Node3D selectedObject in Selected)
			{
				Transform3D newPosition = selectedObject.Transform;
				newPosition.Origin[componentIndex] = newPositionComponent;
				selectedObject.Transform = newPosition;
			}
		}
		private void HandleRotationItemListEdited(TreeItem editedItem)
		{

		}
		private void HandleItemListEdit()
		{
			if (Selected is null)
			{
				//Ignores edits on init.
				return;
			}
			TreeItem editedItem = GetEdited();
			if (editedItem.GetParent().GetIndex() == 0)
			{
				//Positions
				HandlePositionItemListEdited(editedItem);
			}
			else
			{
				//Rotations
				HandleRotationItemListEdited(editedItem);
			}
		}
		private void HandleLocalTransformUpdate(object sender, EventArgs _e)
		{
			if (!Selected.Contains(sender)) {
				GD.PushWarning("PropertyMenu recieved a sender that was not equal to a selected object it contains. Consider yourself saved.");
				return;
			}
			UpdateBaseProperties();
		}
	}
}
