using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Static;

namespace Mallet.src.AssetEditor
{
	public partial class MalletAsset : StormworksLoadable, ISelectable
	{
		public bool IsSelectable { get; set; }

		public event EventHandler LocalTransformChanged;

		public void LoadAsset(XDocument assetDocument)
		{
			LoadFromXML(assetDocument);
			BuildCollider();
		}
		public CollisionShape3D BuildCollider()
		{
			Aabb mergedBounds = new Aabb();
			var children = GetChildren();
			var stormworksChildren = children.OfType<Node3D>().ToList();
			foreach (var child in stormworksChildren)
			{
				Aabb bounds = ProjectResourceResolver.CalculateSpatialBounds(child);
				mergedBounds.Merge(bounds);
			}

			var collisionMesh = new BoxShape3D()
			{
				Size = mergedBounds.Size
			};
			var area = new Area3D();
			var collisionObject = new CollisionShape3D()
			{
				Shape = collisionMesh
			};
			AddChild(area);
			area.AddChild(collisionObject);
			return collisionObject;
		}

		public IPropertyMenuExtension GetMenuExtension()
		{
			throw new NotImplementedException();
		}
	}
}
