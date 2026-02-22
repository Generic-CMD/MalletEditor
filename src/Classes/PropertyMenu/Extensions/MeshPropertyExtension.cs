using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Exceptions.Mesh;
using Mallet.src.Singletons;
using Mallet.src.Static;
using System;
using System.IO;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class MeshPropertyExtension : IPropertyMenuExtension
	{
		private enum ExtensionRootChildren
		{
			Filepath,
			HasPhys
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
			PhysSettings.SetEditable(1, true);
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
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
