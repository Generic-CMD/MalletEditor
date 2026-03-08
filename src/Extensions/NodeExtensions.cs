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
	}
}
