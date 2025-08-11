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
			if (Selected is not null)
			{
				ClearPreviousSelected();
			}
			Visible = true;
			if (selectedObject is ISelectable selected)
			{
				Selected = selectedObject;
				//TODO: EVENT HANDLER DETACHING
				GD.Print(selectedObject.Name);
				selected.LocalTransformChanged += HandleLocalTransformUpdate;
				//Update object specific properties
				TreeItem root = GetRoot();
				TreeItem specificRoot = root.CreateChild(1);
				selected.GetPropertyTree(specificRoot);
				UpdateBaseProperties(); //Update the tree with new selected object.
			}
			else
			{
				throw new ArgumentException("Selected object is not an ISelectable");
			}
		}
		public void Deselect()
		{
			Visible = false;
			ClearPreviousSelected();
		}
		private void UpdateBaseProperties()
		{
			var root = GetRoot();

			var basePropertiesRoot = root.GetChild(0);
			var positionElement = basePropertiesRoot.GetChild(0);
			var rotationElement = basePropertiesRoot.GetChild(1);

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
			UpdateBaseProperties();
		}
	}
}
