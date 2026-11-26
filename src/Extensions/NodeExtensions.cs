using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Mallet.src.Extensions
{
	public static class NodeExtensions
	{
		public static List<Node> RecursiveGetChildren(this Node node)
		{
			List<Node> children = [];
			foreach (Node childNode in node.GetChildren())
			{
				children.Add(childNode);
				if (node.GetChildCount() > 0)
				{
					children.Concat(childNode.RecursiveGetChildren());
				}
			}
			return children;
		}
		public static List<Node> FindNodeDescendantsInGroup(Node node, string groupName)
		{
			var descendantsInGroup = new List<Node>();
			foreach (var child in node.GetChildren())
			{
				if (child.IsInGroup(groupName))
					descendantsInGroup.Add(child);
				descendantsInGroup.AddRange(FindNodeDescendantsInGroup(child, groupName));
			}
			return descendantsInGroup;
		}   
	}
}
