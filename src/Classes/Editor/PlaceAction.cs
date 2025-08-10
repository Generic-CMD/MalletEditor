using Godot;
using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
    public class PlaceAction : IEditorAction
    {
        public string Name { get; }
        private Node3D PlacedObject;
        private Node3D PlacedObjectParent;
        public PlaceAction (Node3D placedObject, Node3D placedObjectParent)
        {
            Name = $"Place: {placedObject.Name}";
            PlacedObject = placedObject;
            PlacedObjectParent = placedObjectParent;
        }
        public void Perform()
        {
            PlacedObject.Visible = true;
            PlacedObjectParent.AddChild(PlacedObject);
        }
        public void Restore()
        {
            PlacedObject.Visible = false;
            PlacedObjectParent.RemoveChild(PlacedObject);
        }
        public void Clear()
        {
            PlacedObject.Free();
        }
    }
}
