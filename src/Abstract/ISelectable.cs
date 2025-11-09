using Godot;
using System;

namespace Mallet.src.Abstract
{
    public interface ISelectable : INode3D
    {
        public event EventHandler LocalTransformChanged;
        public IPropertyMenuExtension GetMenuExtension();
        public CollisionShape3D BuildCollider();
        public bool IsSelectable { get; set; }
		//public bool IsLocked { get; set; }
    }
}
