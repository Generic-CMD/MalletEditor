using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Godot;

namespace Mallet.src.Classes.ObjectModels
{
	//this one is much different, so.. no IstormworksLike
	//CANNOT IMPLEMENT IStormworksLike because the serialization and deserlization requires XDocument rather than XElement
	//Generally it should also be handled differently.
	public partial class StormworksTileTrees : MultiMeshInstance3D
	{
		public StormworksTileTrees(ArrayMesh treeMesh)
		{
			Name = "TileTrees";
			Multimesh = new()
			{
				TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
				Mesh = treeMesh
			};
            VisibilityRangeEnd = 5000;
        }
        public override void _Ready()
        {
            AddToGroup("trees");
        }
        private Transform3D ConvertTreeTransform(XElement TreeElement)
		{
			Vector3 PositionVec = new Vector3(float.Parse(TreeElement.Attribute("x")?.Value ?? "0"), float.Parse(TreeElement.Attribute("y")?.Value ?? "0"), float.Parse(TreeElement.Attribute("z")?.Value ?? "0"));
			float ScaleFloat = float.Parse(TreeElement.Attribute("w")?.Value ?? "1");
			Vector3 ScaleVec = new Vector3(ScaleFloat, ScaleFloat, ScaleFloat);
			Basis ScaledBasis = new Basis();
			ScaledBasis = Basis.Identity;
			ScaledBasis.Scaled(ScaleVec);

			return new Transform3D(ScaledBasis, PositionVec);
		}
		public void LoadFromXML(string filepath)
		{
			string rawXML = File.ReadAllText(filepath);
			XDocument document = XDocument.Parse(rawXML);
			LoadFromXML(document);
		}
		public void LoadFromXML(XDocument TreeDocument)
		{
			int InstanceIndex = 0;
			var TreeElements = TreeDocument.Root.Elements("T");
            Multimesh.InstanceCount = TreeElements.Count();
			foreach (XElement Element in TreeElements)
			{
				var MeshTransform = ConvertTreeTransform(Element.Element("p"));
                Multimesh.SetInstanceTransform(InstanceIndex, MeshTransform);
                InstanceIndex += 1;
            }
		}
		public XDocument SerializeToXML()
		{
			XDocument doc = new XDocument();
			var rootElement = new XElement("Trees");
			doc.Add(rootElement);

			for (int instance = 0; instance < Multimesh.InstanceCount; instance++)
			{
				var treeTransform = Multimesh.GetInstanceTransform(instance);
				//this is critical since I handle erasing trees by setting the instance size to 0, and therefore the tree should not actually be serialized
				if (treeTransform.Basis.Scale.X == 0)
				{
					continue;
				}
				var treeElement = new XElement("T",
					new XElement("p",
						treeTransform.Origin.X != 0 ? new XAttribute("x", treeTransform.Origin.X) : null,
						treeTransform.Origin.Y != 0 ? new XAttribute("y", treeTransform.Origin.Y) : null,
						treeTransform.Origin.Z != 0 ? new XAttribute("z", treeTransform.Origin.Z) : null,
						treeTransform.Basis.Scale.X != 0 ? new XAttribute("w", treeTransform.Basis.Scale.X) : null
					)
				);
				doc.Root.Add(treeElement);
			}
			return doc;
		}
	}
}
 