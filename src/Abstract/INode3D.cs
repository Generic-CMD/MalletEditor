using Godot;

namespace Mallet.src.Abstract
{
	public interface INode3D
	{
		public Transform3D Transform { get; set; }
		public Transform3D GlobalTransform { get; set; }
		public Vector3 Position { get; set; }
		public Vector3 GlobalPosition { get; set; }
		void AddToGroup(StringName group, bool persistent = false);
		void SetNotifyLocalTransform(bool what);
		Node GetParent();
		void AddChild(Node node, bool forcedreadablename = false, Node.InternalMode a = Node.InternalMode.Disabled);

	}
}
