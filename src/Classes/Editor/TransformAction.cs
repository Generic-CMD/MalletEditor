using Godot;
using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
    public class TransformAction : IEditorAction
    {
        //TODO: THIS NEEDS TO TAKE IENUMERABLE (FOR MULTISELECT)
        public string Name { get; }
        private Node3D MovedObject;
        private Transform3D NewTransform;
        private Transform3D OldTransform;
        public TransformAction(Node3D movedObject,Transform3D newTransform)
        {
            MovedObject = movedObject;
            NewTransform = newTransform;
            OldTransform = movedObject.Transform;
            Name = $"Move Object: {movedObject.Name}";
        }
        public void Perform()
        {
            MovedObject.Transform = NewTransform;
        }
        public void Restore()
        {
            MovedObject.Transform = OldTransform;
        }
        public void Clear() { }
    }
}
