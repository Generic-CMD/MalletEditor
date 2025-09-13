using Godot;
using System;

namespace Mallet.src.Abstract
{
    public interface ISelectable
    {
        public event EventHandler LocalTransformChanged;
        public Transform3D Transform { get; set; }
        public Vector3 Position { get; set; }
        public Transform3D GlobalTransform { get; set; }
        public IPropertyMenuExtension GetMenuExtension();
        public CollisionShape3D CreateCollider();
        public bool IsSelectable { get; set; }
    }
}
