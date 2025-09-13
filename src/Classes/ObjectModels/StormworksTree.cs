using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.PropertyGridInternal;
using System.Xml.Linq;
using Godot;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Singletons;

namespace Mallet.src.Classes.ObjectModels
{
    //this one is much different, so.. no IstormworksLike
    //TODO: Maybe change class name to StormworksTrees or StormworksTileTrees
    internal partial class StormworksTree : MultiMeshInstance3D
    {

        public string AttributeName { get; set; }
        public string MeshPath { get; set; }
        public override void _Ready()
        {
            Name = "TileTrees";
        }
        public void CreateEmptyArea()
        {
            Multimesh = new MultiMesh();
            Multimesh.TransformFormat = MultiMesh.TransformFormatEnum.Transform3D;
            Multimesh.Mesh = CreateTreeMesh(MeshPath);
        }
        public Transform3D SourceTreeTransform(XElement TreeElement)
        {
            Vector3 PositionVec = new Vector3(float.Parse(TreeElement.Attribute("x")?.Value ?? "0"),float.Parse(TreeElement.Attribute("y")?.Value ?? "0"), float.Parse(TreeElement.Attribute("z")?.Value ?? "0"));
            float ScaleFloat = float.Parse(TreeElement.Attribute("w")?.Value ?? "1");
            Vector3 ScaleVec = new Vector3(ScaleFloat, ScaleFloat, ScaleFloat);
            Basis ScaledBasis = new Basis();
            ScaledBasis = Basis.Identity;
            ScaledBasis.Scaled(ScaleVec);

            return new Transform3D(ScaledBasis, PositionVec);
        }
        public ArrayMesh CreateTreeMesh(string filePath)
        {
            return StormworksMeshConverter.FromFile(filePath);
        }

        public void LoadAllFromXML()
        {
            int InstanceIndex = 0;

            GD.Print($"Attribute Name: {AttributeName}");

            FileInteractionCheck FileCheckNode = GetNode<FileInteractionCheck>("/root/Root/FileInteractionCheck");
            

            string FullPath = $"{EditorPreferences.StormworksSteamDirectory}/rom/data/tiles/{AttributeName}";

            FullPath = FileCheckNode.CheckExistanceInMod(FullPath);

            if (!File.Exists(FullPath))
            {
                GD.Print($"Attribute does not exist for {AttributeName} .. Path: {FullPath}");
                return; 
            }
            else
            {
                GD.Print($"Attribute Found for Tile {AttributeName}.. Path {FullPath}");
            }
                string RawText = File.ReadAllText(FullPath);
            XDocument AttributeDocument = XDocument.Parse(RawText);
            var TreeElements = AttributeDocument.Root.Elements("T");

            MultiMesh TreeMultiMesh = new();
            TreeMultiMesh.TransformFormat = MultiMesh.TransformFormatEnum.Transform3D;
            TreeMultiMesh.InstanceCount = (File.ReadLines(FullPath).Count())/3;
            TreeMultiMesh.Mesh = CreateTreeMesh(MeshPath);
            foreach (XElement Element in TreeElements)
            {
                InstanceIndex += 1;

                var MeshTransform = SourceTreeTransform(Element.Element("p"));
                TreeMultiMesh.SetInstanceTransform(InstanceIndex, MeshTransform);
            }

            Multimesh = TreeMultiMesh;
            VisibilityRangeEnd = 5000;
        }

        public XDocument SerializeToXML()
        {
            XDocument doc = new XDocument();
            var rootElement = new XElement("Trees");
            doc.Add(rootElement);

            for (int instance = 0; instance < Multimesh.InstanceCount; instance++)
            {
                var treeTransform = Multimesh.GetInstanceTransform(instance);
                // this is critical since I handle erasing trees by setting the instance size to 0, and therefore the tree should not actually be serialized
                if (treeTransform.Basis.Scale.X == 0)
                {
                    continue;
                }
                var treeElement = new XElement("T",
                    new XElement("p",
                        treeTransform.Origin.X != 0? new XAttribute("x", treeTransform.Origin.X) : null,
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
 