using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Converters;

namespace Mallet.src.Classes.ObjectModels
{
    //this one is much different, so.. no IstormworksLike
    internal partial class StormworksTree : MultiMeshInstance3D
    {
        private TileCacheGlobal globalData;
        public string AttributeName { get; set; }
        public string MeshPath { get; set; }
        public override void _Ready()
        {
            Name = "TileTrees";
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
            globalData = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
            GD.Print($"Attribute Name: {AttributeName}");

            string FullPath = $"{globalData.SteamAppFilepath}/rom/data/tiles/{AttributeName}";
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
    }
}
 