using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;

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
			var children = GetChildren();
			//TODO: Maybe linq
			foreach (var child in children)
			{

			}
			var rect3D = Node3D.GetAAB
		}

		public IPropertyMenuExtension GetMenuExtension()
		{
			throw new NotImplementedException();
		}
	}
}
