using Godot;
using Mallet.src.Classes.PropertyMenu;
using System;
using System.Collections.Generic;

namespace Mallet.src.Abstract
{
    public interface ISelectable : INode3D
    {
        public event EventHandler LocalTransformChanged;
		/// <summary>
		/// The property menu extensions returned by the object.
		/// </summary>
		/// <remarks>
		/// The first extension in the list will be rendered first and so on.
		/// </remarks>
        public PropertyExtensionGroup GetMenuExtension();
		/// <summary>
		/// Builds the collider for the object to be selected in-editor
		/// </summary>
		/// <returns>The CollisionShape3D of the object</returns>
        public CollisionShape3D BuildCollider();
        public bool IsSelectable { get; set; }
		//Should invoke the LocalTransformChanged event when notified about transform change.
		public void _Notification(int what);
		//public bool IsLocked { get; set; }
    }
}
