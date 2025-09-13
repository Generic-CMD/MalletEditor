using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Singletons;
using System;
using System.Xml.Linq;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
    public class MeshPropertyExtension : IPropertyMenuExtension
    {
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
            MeshPather.SetText(1, AttachedMesh.FilePath);
            MeshPather.SetEditable(1, true);

            TreeItem PhysSettings = extensionRoot.CreateChild();
            PhysSettings.SetText(0, "Has Phys");
            PhysSettings.SetCellMode(1, TreeItem.TreeCellMode.Check);
            PhysSettings.SetEditable(1, true);
            PhysSettings.SetChecked(1, AttachedMesh.HasPhys);
        }
        public void HandleItemEdited(object extensionItemObject, EventArgs _)
        {
            TreeItem editedItem = extensionItemObject as TreeItem;
            if (editedItem.GetIndex() == 0)
            {
                AttachedMesh.Name = editedItem.GetText(1);
            }
            else if (editedItem.GetIndex() == 1)
            {
                //TODO: Figure out filepath vs filename EVERYWHERE
                AttachedMesh.FilePath = editedItem.GetText(1);

                AttachedMesh.LoadMesh($"{EditorPreferences.Instance.Data.StormworksSteamDirectory}/rom/{AttachedMesh.FilePath}");
            }
            /*            else if (editedItem.GetIndex() == 2)
                        {
                            PhysFilePath = editedItem.GetText(1);
                            if (ChildPhysicsObject != null)
                            {
                                RemoveChild(ChildPhysicsObject);
                                ChildPhysicsObject.QueueFree();
                            }

                        }
                        else if (editedItem.GetIndex() == 3)
                        {
                            bool isChecked = editedItem.IsChecked(1);
                            HasPhys = isChecked;
                            if (!HasPhys)
                            {
                                if (ChildPhysicsObject != null)
                                {
                                    RemoveChild(ChildPhysicsObject);
                                    ChildPhysicsObject.QueueFree();
                                }
                            }
                            else
                            {
                                StormworksPhys phys = new();
                                AddChild(phys);
                                string filepath = $"{GlobalVariables.SteamAppFilepath}/rom/{PhysFilePath}";
                                phys.LoadFromFile(filepath);
                                AssociateChildPhys(phys, filepath);
                            }
                        }
                        else if (editedItem.GetIndex() == 4)
                        {
                            ParentID = editedItem.GetText(1);
                        }*/
        }
    }
}
