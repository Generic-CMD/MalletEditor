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
		//Should invoke the LocalTransformChanged event when notified about transform change.
		public void _Notification(int what);
		//public bool IsLocked { get; set; }
    }
}
