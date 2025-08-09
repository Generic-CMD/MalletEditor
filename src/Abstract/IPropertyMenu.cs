using Godot;
using System;

namespace Mallet.src.Abstract
{
    public interface IPropertyMenu
    {
        public event EventHandler LocalTransformChanged;
        public void GetPropertyTree(TreeItem root);
    }
}
