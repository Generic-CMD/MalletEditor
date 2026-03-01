using System;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class MeshPropertyExtension : IPropertyMenuExtension
	{
		private enum ExtensionRootChildren
		{
			Filepath,
			HasPhys,
			IsTerrain
		}
		private readonly StormworksMesh AttachedMesh;
		public MeshPropertyExtension(StormworksMesh attachedMesh)
		{
			AttachedMesh = attachedMesh;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Mesh");

			TreeItem MeshPather = extensionRoot.CreateChild();
			MeshPather.SetText(0, "Mesh Filepath");
			MeshPather.SetText(1, AttachedMesh.RomPath);
			MeshPather.SetEditable(1, true);

			TreeItem PhysSettings = extensionRoot.CreateChild();
			PhysSettings.SetText(0, "Has Phys");
			PhysSettings.SetCellMode(1, TreeItem.TreeCellMode.Check);
			PhysSettings.SetChecked(1, AttachedMesh.GetAttachedPhys() is not null);
			PhysSettings.SetEditable(1, true);

			TreeItem IsTerrain = extensionRoot.CreateChild();
			IsTerrain.SetText(0, "Is Terrain");
			IsTerrain.SetCellMode(1, TreeItem.TreeCellMode.Check);
			IsTerrain.SetChecked(1, AttachedMesh.IsTerrain);
			IsTerrain.SetEditable(1, true);

			if (AttachedMesh.GetAttachedPhys() is not null)
			{
				PhysSettings.SetChecked(1, true);
			}
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			int index = editedItem.GetIndex();
			switch ((ExtensionRootChildren)index)
			{
				case ExtensionRootChildren.Filepath:
					throw new NotImplementedException("Mesh set filepath");
				case ExtensionRootChildren.HasPhys:
					if (editedItem.IsChecked(1))
					{
						//TODO: Attach phys???
						throw new NotImplementedException("Mesh set phys");
					}
					else
					{
						throw new NotImplementedException("Mesh detach phys");
					}
				case ExtensionRootChildren.IsTerrain:
					AttachedMesh.IsTerrain = editedItem.IsChecked(1);
					break;
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
