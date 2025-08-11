using Godot;
using System;

namespace Mallet.src.Abstract
{
    public interface ISelectable
    {
        public event EventHandler LocalTransformChanged;
        public void GetPropertyTree(TreeItem specificRoot);
        public CollisionShape3D CreateCollider();
        public bool IsSelectable { get; set; }
    }
}
