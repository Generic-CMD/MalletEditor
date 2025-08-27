using Godot;
using Mallet.src.Abstract;

namespace Mallet.src.Classes.Editor
{
    public class PlaceAction : IEditorAction
    {
        //TODO: THIS NEEDS TO TAKE IENUMERABLE(?)
        public string Name { get; }
        private Node3D PlacedObject;
        private Node3D PlacedObjectParent;
        public PlaceAction (Node3D placedObject, Node3D placedObjectParent)
        {
            Name = $"Place: {placedObject.Name}";
            PlacedObject = placedObject;
            PlacedObjectParent = placedObjectParent;
        }
        public void Redo()
        {
            PlacedObject.Visible = true;
            PlacedObjectParent.AddChild(PlacedObject);
        }
        public void Undo()
        {
            PlacedObject.Visible = false;
            PlacedObjectParent.RemoveChild(PlacedObject);
        }
        public void Clear()
        {
            if (PlacedObject.GetParent() is null) //the action was undone, node is orphaned and should be clear'd
            {
                PlacedObject.QueueFree();
            }
        }
    }
}
