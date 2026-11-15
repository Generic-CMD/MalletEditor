using System;
using System.IO;
using System.Linq.Expressions;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Extensions;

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
		TreeItem PhysPathItem;
		TreeItem PhysSettingsItem;
		TreeItem PhysParentItem;
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Mesh");

			TreeItem MeshPather = extensionRoot.CreateChild();
			MeshPather.SetText(0, "Mesh Filepath");
			MeshPather.SetText(1, AttachedMesh.RomPath);
			MeshPather.SetEditable(1, true);
			StormworksPhys physMesh = AttachedMesh.GetAttachedPhys();
			PhysSettingsItem = extensionRoot.CreateChild();
			PhysSettingsItem.SetText(0, "Has Phys");
			PhysSettingsItem.SetCellMode(1, TreeItem.TreeCellMode.Check);
			PhysSettingsItem.SetChecked(1, physMesh is not null);
			PhysSettingsItem.SetEditable(1, true);

			if (PhysSettingsItem.IsChecked(1))
			{
				PhysPathItem = PhysSettingsItem.CreateChild();
				PhysPathItem.SetText(0, "Phys Filepath");
				PhysPathItem.SetText(1,physMesh.RomPath);
				PhysPathItem.SetEditable(1, true);

				PhysParentItem = PhysSettingsItem.CreateChild();
				PhysParentItem.SetText(0, "Phys Parent ID");
				PhysParentItem.SetText(1, physMesh.ParentId);
				PhysParentItem.SetEditable(1, true);

			}

			TreeItem IsTerrain = extensionRoot.CreateChild();
			IsTerrain.SetText(0, "Is Terrain");
			IsTerrain.SetCellMode(1, TreeItem.TreeCellMode.Check);
			IsTerrain.SetChecked(1, AttachedMesh.IsTerrain);
			IsTerrain.SetEditable(1, true);
		}
		public void CreatePhysFileItem(string path)
		{
			PhysPathItem = PhysSettingsItem.CreateChild();
			PhysPathItem.SetText(0, "Phys Filepath");
			PhysPathItem.SetEditable(1, true);

			PhysParentItem = PhysSettingsItem.CreateChild();
			PhysParentItem.SetText(0, "Phys Parent ID");
			PhysParentItem.SetEditable(1, true);
			StormworksPhys phys;
			try
			{
				phys = StormworksPhys.LoadFromMesh(path);
				AttachedMesh.AddStormworksObject(phys);
				PhysPathItem.SetText(1, AttachedMesh.GetAttachedPhys().RomPath);
			}
			catch (Exception e) 
			{
				ExceptionDialog.Instance("Cannot create phys!", e);
				PhysSettingsItem.SetChecked(1,false);
			}
		}
		public void HandleItemEdited(TreeItem editedItem)
		{
			int index = editedItem.GetIndex();
			var parent = editedItem.GetParent();
			if (parent.GetText(0) == "Mesh")
			{
				switch ((ExtensionRootChildren)index)
				{
					case ExtensionRootChildren.Filepath:
						AttachedMesh.LoadMesh(editedItem.GetText(1));
						break;
					case ExtensionRootChildren.HasPhys:
						if (editedItem.IsChecked(1))
						{
							if (PhysPathItem is null)
							{
								UserFieldDialog.Instance("Please provide a rom-relative filepath for the attached phys!", (string path) => CreatePhysFileItem(path));
							}
						}
						else
						{
							GD.Print("Attempting to remove phys");
							var attachedPhys = AttachedMesh.GetAttachedPhys();
							if (attachedPhys is null) NotificationDialog.Instance("No child phys found!");
							AttachedMesh.RemoveChild(attachedPhys);
							attachedPhys.QueueFree();
							PhysSettingsItem.RemoveChild(PhysPathItem);
							PhysSettingsItem.RemoveChild(PhysParentItem);
							PhysPathItem = null;
						}
						break;
					case ExtensionRootChildren.IsTerrain:
						AttachedMesh.IsTerrain = editedItem.IsChecked(1);
						break;
				}
			}
			else
			{
				if (index == 0)
				{
					AttachedMesh.GetAttachedPhys().LoadMesh(editedItem.GetText(1));	
				}
				else
				{
					AttachedMesh.GetAttachedPhys().ParentId = editedItem.GetText(1);
				}
			}
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
