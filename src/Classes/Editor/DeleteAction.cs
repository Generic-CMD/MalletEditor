using Godot;
using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
    public struct DeletedObject(Node3D deleted, Node3D parent)
    {
        public Node3D Deleted { get; set; } = deleted;
        public Node3D Parent { get; set; } = parent;
    }
    public class DeleteAction : IEditorAction
    {
        //TODO: THIS NEEDS TO TAKE IENUMERABLE
        public string Name { get; }
        private List<DeletedObject> DeletedObjects = new();
        public DeleteAction(List<Node3D> deletedObjects)
        {
            foreach (Node3D deletedObject in deletedObjects)
            {
                DeletedObjects.Add(new DeletedObject(deletedObject, deletedObject.GetParent<Node3D>()));
            }
        }
        public void Redo()
        {
            foreach (DeletedObject deletedObject in DeletedObjects)
            {
                deletedObject.Parent.RemoveChild(deletedObject.Deleted);
            }
        }
        public void Undo()
        {
            foreach (DeletedObject deletedObject in DeletedObjects)
            {
                deletedObject.Parent.AddChild(deletedObject.Deleted);
            }
        }
        public void Clear()
        {
            foreach (DeletedObject deletedObject in DeletedObjects)
            {
                if (deletedObject.Parent is null)
                {
                    deletedObject.Deleted.Free();
                }
            }
        }
    }
}
