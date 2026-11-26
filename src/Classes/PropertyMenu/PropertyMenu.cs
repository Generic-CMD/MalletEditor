using System;
using System.Collections.Generic;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;

namespace Mallet.src.Classes.PropertyMenu
{
	/// <summary>
	/// Basic tree for all selectable objects.
	/// <code>
	/// The structure of the tree is as follows;
	/// 
	/// HiddenRoot (0)
	///		->GenericRoot(0)
	///		->ExtensionRoot(1)
	///		->ExtensionRoot(2)
	///		->ExtensionRoot(3)
	///		...
	/// </code>
	/// </summary>
	[GlobalClass]
	public partial class PropertyMenu : Tree
	{
		public ISelectable Selected { get; private set; }
		private PropertyExtensionGroup MenuExtensions;

		private TreeItem HiddenRoot;
		private TreeItem GenericRoot;
		/// <summary>
		/// The roots of extensions on the property menu, corresponding with the order of the <see cref="PropertyExtensionGroup"></see>
		/// </summary>
		/// <remarks>
		/// When accessing MenuExtensions using the indexes from ExtensionRoot TreeItems, accessors should subtract the index by 2 to account for the <see cref="GenericRoot"/> and <see cref="HiddenRoot"/>
		/// </remarks>
		private readonly List<TreeItem> ExtensionRoots = [];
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

			TreeItem parentTile = HiddenRoot.CreateChild();
			parentTile.SetText(0, "Parent Tile");

			GenericRoot = HiddenRoot.CreateChild();

			GenericRoot.SetText(0, "Transforms");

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
			ButtonClicked += HandleButtonClicked;
		}
		public override void _ExitTree()
		{
			ItemEdited -= HandleItemListEdit;
			ClearPreviousSelected();
		}
		private void ClearPreviousSelected()
		{
			foreach (TreeItem extensionRoot in ExtensionRoots)
			{
				HiddenRoot.RemoveChild(extensionRoot);
				extensionRoot.Free();
			}
			ExtensionRoots.Clear();
			MenuExtensions?.Dispose();
			if (Selected is not null)
			{
				Selected.LocalTransformChanged -= HandleLocalTransformUpdate;
			}
			Selected = null;
			MenuExtensions = null;
		}
		public void Select(ISelectable selected)
		{
			if (Selected is not null)
			{
				ClearPreviousSelected();
			}
			Selected = selected;
			MenuExtensions = selected.GetMenuExtension();
			selected.LocalTransformChanged += HandleLocalTransformUpdate;
			UpdateBaseProperties(); //Update the tree with new selected object.
			foreach (IPropertyMenuExtension menuExtension in MenuExtensions)
			{
				//Create an extension root for every MenuExtension in the group.
				var extensionRoot = HiddenRoot.CreateChild();
				ExtensionRoots.Add(extensionRoot);
				menuExtension.GetPropertyExtension(extensionRoot);
			}
			Visible = true;
		}
		public void Deselect()
		{
			ClearPreviousSelected();
			Visible = false;
		}
		private void UpdateBaseProperties()
		{
			var transformElement = HiddenRoot.GetChild(0);

			var parent = Selected.GetParent();
			if (parent is StormworksTileBase)
			{
				transformElement.SetText(1, parent.Name);
			}
			else
			{
				transformElement.SetText(1, parent.GetParent().Name); //HACK: this isnt pretty but until we have a way to identify if a phys is attached to a mesh, this is the only way
			}

			var positionElement = GenericRoot.GetChild(0);
			var rotationElement = GenericRoot.GetChild(1);

			Vector3 euler = Selected.Transform.Basis.GetEuler();
			for (int i = 0; i < 3; i++)
			{
				//TODO: MAKE POSITION ALWAYS RELATIVE TO TILE
				var positionComponentElement = positionElement.GetChild(i);
				positionComponentElement.SetText(1, $"{Selected.Position[i]}");

				var rotationComponentElement = rotationElement.GetChild(i);
				rotationComponentElement.SetText(1, $"{euler[i] * 180f / float.Pi}");
			}
		}
		private TreeItem GetMenuRoot(TreeItem item)
		{
			TreeItem parent = item.GetParent();
			while (parent != null)
			{
				if (ExtensionRoots.Contains(parent)) return parent;
				if (parent == GenericRoot) return parent;
				parent = parent.GetParent();
			}
			return null;
		}
		private IPropertyMenuExtension GetExtensionFromRootIndex(int index)
		{
			return MenuExtensions[index - 2];
		}
		private void HandlePositionItemListEdited(TreeItem editedItem)
		{
			int componentIndex = editedItem.GetIndex();
			float newPositionComponent = NumericInput.ReadFloat(editedItem,  Selected.Transform.Origin[componentIndex]);
			//if (!parseResult)
			//{
				//editedItem.SetText(1, Selected.Transform.Origin[componentIndex].ToString());
				//return;
			//}
			Transform3D newPosition = Selected.Transform;
			newPosition.Origin[componentIndex] = newPositionComponent;
			Selected.Transform = newPosition;
		}
		private void HandleRotationItemListEdited(TreeItem editedItem)
		{
			int componentIndex = editedItem.GetIndex();
			Vector3 currentEuler = Selected.Transform.Basis.GetEuler();
			float newRotationDegrees = NumericInput.ReadFloat(editedItem, (currentEuler[componentIndex] * 180f / float.Pi));
			
			//if (!parseResult)
			//{
				//editedItem.SetText(1, (currentEuler[componentIndex] * 180f / float.Pi).ToString());
				//return;
			//}

			Vector3 newEuler = currentEuler;
			newEuler[componentIndex] = newRotationDegrees * float.Pi / 180f;

			Transform3D newTransform = Selected.Transform;
			var oldScale = newTransform.Basis.Scale;
			newTransform.Basis = Basis.FromEuler(newEuler);
			newTransform.Basis = newTransform.Basis.Scaled(oldScale);
			Selected.Transform = newTransform;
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
			TreeItem menuRoot = GetMenuRoot(editedItem);
			//HACK: this is a bit yucky but it works
			if (menuRoot == GenericRoot)
			{
				if (Selected.Locked) return;
				HandleTransformsEdited(editedItem);
			}
			else if (ExtensionRoots.Contains(menuRoot))
			{
				var extension = GetExtensionFromRootIndex(menuRoot.GetIndex());
				extension.HandleItemEdited(editedItem);
			}
		}
		private void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex)
		{
			TreeItem menuRoot = GetMenuRoot(clickedButton);
			if (ExtensionRoots.Contains(menuRoot))
			{
				var extension = GetExtensionFromRootIndex(menuRoot.GetIndex());
				extension.HandleButtonClicked(clickedButton, column, id, mouseButtonIndex);
			}
		}
		private void HandleLocalTransformUpdate(object sender, EventArgs _e)
		{
			UpdateBaseProperties();
		}
	}
}
