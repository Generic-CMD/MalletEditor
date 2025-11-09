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
			MeshId = 0,
			Filepath = 1,
			HasPhys = 2
		}
		private readonly StormworksMesh AttachedMesh;
		public MeshPropertyExtension(StormworksMesh attachedMesh)
		{
			AttachedMesh = attachedMesh;
		}
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Mesh");

			TreeItem MeshIdentifier = extensionRoot.CreateChild();
			MeshIdentifier.SetText(0, "ID");
			MeshIdentifier.SetText(1, AttachedMesh.Name);
			MeshIdentifier.SetEditable(1, true);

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
		public void HandleItemEdited(object extensionItemObject, EventArgs _)
		{
			TreeItem editedItem = extensionItemObject as TreeItem;
			int index = editedItem.GetIndex();
			switch ((ExtensionRootChildren)index)
			{
				case ExtensionRootChildren.MeshId:
                    AttachedMesh.Name = editedItem.GetText(1);
                    break;
				case ExtensionRootChildren.Filepath:
                    string newFilePath = $"{EditorPreferences.StormworksSteamDirectory}/rom/{editedItem.GetText(1)}";
                    newFilePath = ProjectResourceResolver.FilePathExistsInMod(newFilePath);
                    if (!File.Exists(newFilePath))
                    {
                        throw new NotImplementedException("ERROR HANDLING FOR BAD MESH1");
                    }
                    try
                    {
                        AttachedMesh.LoadMesh(newFilePath);
                    }
                    catch (Exception ex)
                    {
						GD.Print(ex);
                        throw new NotImplementedException("ERROR HANDLING FOR BAD MESH2");
                    }
                    break;
				case ExtensionRootChildren.HasPhys:
                    if (editedItem.IsChecked(1))
                    {
                        //TODO: Attach phys???

                    }
                    else
                    {	
                        //Detach phys
                        StormworksPhys attachedPhys = AttachedMesh.GetAttachedPhys();
                    }
                    break;
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
