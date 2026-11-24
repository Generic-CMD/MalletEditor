using System;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	//TODO: PRESETS FOR SIZE
	public class EditAreaPropertyExtension : IPropertyMenuExtension
	{
		private enum TreeTypes
		{
			id,
			parentid,
			gridsize,
			isstatic,
			isinvis
		}
		private StormworksEditArea AttachedEditArea;
		private TreeItem ScaleX, ScaleY, ScaleZ;
		public EditAreaPropertyExtension(StormworksEditArea editArea)
		{
			AttachedEditArea = editArea;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Edit Area");
			#region Scale Specific Tree
			TreeItem TreeScaleParent = extensionRoot.CreateChild();
			TreeScaleParent.SetText(0, "Edit Area Size");
			ScaleX = TreeScaleParent.CreateChild();
			ScaleX.SetText(1, AttachedEditArea.Scale.X.ToString());
			ScaleX.SetText(0, "X");
			ScaleX.SetEditable(1, true);
			ScaleY = TreeScaleParent.CreateChild();
			ScaleY.SetText(1, AttachedEditArea.Scale.Y.ToString());
			ScaleY.SetText(0, "Y");
			ScaleY.SetEditable(1, true);
			ScaleZ = TreeScaleParent.CreateChild();
			ScaleZ.SetText(1, AttachedEditArea.Scale.Z.ToString());
			ScaleZ.SetText(0, "Z");
			ScaleZ.SetEditable(1, true);
			AttachedEditArea.LocalTransformChanged += HandleScaleChange;
			#endregion
			TreeItem TreeGrid = extensionRoot.CreateChild();
			TreeGrid.SetText(0, "Grid Size");
			TreeGrid.SetText(1, AttachedEditArea.GridSize.ToString());
			TreeGrid.SetEditable(1, true);
			TreeItem TreeStatic = extensionRoot.CreateChild();
			TreeStatic.SetText(0, "Is Static");
			TreeStatic.SetCellMode(1, TreeItem.TreeCellMode.Check);
			TreeStatic.SetChecked(1, AttachedEditArea.IsStatic);
			TreeStatic.SetEditable(1, true);
			TreeItem TreeInvis = extensionRoot.CreateChild();
			TreeInvis.SetText(0, "Is Invisible Vehicle");
			TreeInvis.SetCellMode(1, TreeItem.TreeCellMode.Check);
			TreeInvis.SetChecked(1, AttachedEditArea.IsInvisibleVehicle);
			TreeInvis.SetEditable(1, true);
		}
		private void HandleScaleChange(object sender, EventArgs e)
		{
			ScaleX.SetText(1, AttachedEditArea.Scale.X.ToString());
			ScaleY.SetText(1, AttachedEditArea.Scale.Y.ToString());
			ScaleZ.SetText(1, AttachedEditArea.Scale.Z.ToString());
		}
		public void Dispose()
		{
			AttachedEditArea.LocalTransformChanged -= HandleScaleChange;
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			var editedBool = editedItem.IsChecked(1);
			var TreeIndex = editedItem.GetIndex();
			GD.Print(editedItem.GetText(0));
			if (editedItem.GetParent().GetText(0) != "Edit Area Size")
			{
				switch (TreeIndex)
				{
					case (int)TreeTypes.gridsize:
						AttachedEditArea.GridSize = NumericInput.ReadInt(editedItem, AttachedEditArea.GridSize); break;
					case (int)TreeTypes.isstatic:
						AttachedEditArea.IsStatic = editedBool; break;
					case (int)TreeTypes.isinvis:
						AttachedEditArea.IsInvisibleVehicle = editedBool; break;
				}
			}
			else
			{
				switch (TreeIndex)
				{
					case 0:
						AttachedEditArea.Scale = new Vector3(NumericInput.ReadFloat(editedItem, AttachedEditArea.Scale.X), AttachedEditArea.Scale.Y, AttachedEditArea.Scale.Z);
						break;
					case 1:
						AttachedEditArea.Scale = new Vector3(AttachedEditArea.Scale.X, NumericInput.ReadFloat(editedItem, AttachedEditArea.Scale.Y), AttachedEditArea.Scale.Z);
						break;
					case 2:
						AttachedEditArea.Scale = new Vector3(AttachedEditArea.Scale.X, AttachedEditArea.Scale.Y, NumericInput.ReadFloat(editedItem, AttachedEditArea.Scale.Z));
						break;
				}
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}