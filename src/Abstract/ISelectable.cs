using Godot;
using Mallet.src.Classes.PropertyMenu;
using System;

namespace Mallet.src.Abstract
{
    public interface ISelectable : INode3D
    {
		/// <summary>
		/// Fired whenever the transform of the object changes.
		/// </summary>
		/// <remarks>
		/// All ISelectable objects implementing this interface <b>must</b> do so using the Godot notifiaction system to fire this event.
		/// </remarks>
        public event EventHandler LocalTransformChanged;
		/// <summary>
		/// The property menu extensions returned by the object.
		/// </summary>
		/// <remarks>
		/// The first extension in the list will be rendered first and so on.
		/// </remarks>
		public PropertyExtensionGroup GetMenuExtension();
		/// <summary>
		/// Can the object be scaled by the gizmo
		/// </summary>
		public bool Scalable { get; set; }
		/// <summary>
		/// Can the object be moved by the gizmo (True for terrain meshes by default)
		/// </summary>
		public bool Locked { get; set; }
		/// <summary>
		/// Can the object be selected?
		/// </summary>
		public bool Selectable { get; set; }
		/// <summary>
		/// Builds the collider for the object to be selected in-editor
		/// </summary>
		/// <returns>The CollisionShape3D of the object</returns>
        public CollisionShape3D BuildCollider();
		/// <summary>
		/// Should invoke the LocalTransformChanged event when notified about transform change.
		/// </summary>
		/// <remarks>
		/// Not called by anyone using this interface.
		/// </remarks>
		/// <param name="what"></param>
		public void _Notification(int what);
	}
}
