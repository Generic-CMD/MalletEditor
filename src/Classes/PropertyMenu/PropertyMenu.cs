using Godot;
using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.PropertyMenu
{
	/// <summary>
	/// Basic tree for all selectable elements.
	/// </summary>
	[GlobalClass]
	public partial class PropertyMenu : Tree
	{
		private event EventHandler ExtensionItemEdited;
		private event EventHandler ExtensionButtonClicked;

		public ISelectable Selected { get; private set; }
		private IPropertyMenuExtension MenuExtension;

		private TreeItem HiddenRoot;
		private TreeItem GenericRoot;
		private TreeItem ExtensionRoot;

		public PropertyMenu()
		{
			Columns = 2;
			Name = "PropertyMenu";
			Visible = false;
			HideRoot = true;
		}
		public override void _Ready()
		{
			HiddenRoot = CreateItem();

			GenericRoot = HiddenRoot.CreateChild();
			GenericRoot.SetText(0,"Transforms");

			var positionElement = GenericRoot.CreateChild();
			var rotationElement = GenericRoot.CreateChild();

			positionElement.SetText(0, "Position");
			positionElement.SetSelectable(1, false);

			rotationElement.SetText(0, "Rotation");
			rotationElement.SetSelectable(1, false);

			String[] componentElementNames = { "X", "Y", "Z" };

			for (int i = 0; i < 3; i++)
			{
				string componentElementName = componentElementNames[i];

				var positionComponentElement = positionElement.CreateChild();
				positionComponentElement.SetText(0, componentElementName);
				positionComponentElement.SetSelectable(0, false);
				positionComponentElement.SetEditable(1, true);

				var rotationComponentElement = rotationElement.CreateChild();
				rotationComponentElement.SetText(0, componentElementName);
				rotationComponentElement.SetSelectable(0, false);
				rotationComponentElement.SetEditable(1, true);

            }
			ItemEdited += HandleItemListEdit;
		}
		public override void _ExitTree()
		{
			ItemEdited -= HandleItemListEdit;
			ClearPreviousSelected();
		}
		private void ClearPreviousSelected()
		{
			HiddenRoot.RemoveChild(ExtensionRoot);
            ExtensionRoot.Free();
            ExtensionRoot = null;
			if (Selected is not null)
			{
                Selected.LocalTransformChanged -= HandleLocalTransformUpdate;
                ExtensionItemEdited -= MenuExtension.HandleItemEdited;
            }
			Selected = null;
			MenuExtension = null;
		}
        public void Select(ISelectable selected)
		{
			if (Selected is not null)
			{
				ClearPreviousSelected();
			}			
			Selected = selected;
			MenuExtension = selected.GetMenuExtension();
			ExtensionItemEdited += MenuExtension.HandleItemEdited;
			ButtonClicked += MenuExtension.HandleButtonClicked;
			selected.LocalTransformChanged += HandleLocalTransformUpdate;
			//Update object specific properties
			UpdateBaseProperties(); //Update the tree with new selected object.
            ExtensionRoot = HiddenRoot.CreateChild();
			MenuExtension.GetPropertyExtension(ExtensionRoot);
			Visible = true;
		}
        public void Deselect()
		{
            ClearPreviousSelected();
            Visible = false;
		}
		private void UpdateBaseProperties()
		{
			var positionElement = GenericRoot.GetChild(0);
			var rotationElement = GenericRoot.GetChild(1);

			Vector3 euler = Selected.Transform.Basis.GetEuler();
			for (int i = 0; i < 3; i++)
			{
				//MAKE POSITION ALWAYS RELATIVE TO TILE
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
		private void HandleTransformsEdited(TreeItem editedItem)
		{
            if (editedItem.GetParent().GetIndex() == 0)
            {
                HandlePositionItemListEdited(editedItem);
            }
            else
            {
                HandleRotationItemListEdited(editedItem);
            }
        }
		private void HandleItemListEdit()
		{ 
			if (Selected is null)
			{
				//Ignores edits on init.
				return;
			}
			TreeItem editedItem = GetEdited();
			TreeItem previousParent = editedItem;
			//HACK: this is a bit yucky but it works
			while (true)
			{
				TreeItem parent = previousParent.GetParent();
				if (parent is null)
				{
					return;
				}
				if (parent == ExtensionRoot)
				{
					ExtensionItemEdited?.Invoke(editedItem, EventArgs.Empty);
					break;
				}
				else if (parent == GenericRoot)
				{
					HandleTransformsEdited(editedItem);
					break;
				}
				previousParent = parent;
			}
		}
		private void HandleLocalTransformUpdate(object sender, EventArgs _e)
		{
			UpdateBaseProperties();
		}
	}
}
