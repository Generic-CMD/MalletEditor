using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksOmniLight : OmniLight3D//, // IStormworksSerializable, IStormworksLoadable, IPropertyMenu
    {
        TileCacheGlobal globalData;
        ShaderMaterial WireframeMaterial;
        public StormworksOmniLight()
        {
            SetNotifyLocalTransform(true);
        }

        public override void _Ready()
        {
            globalData = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
            WireframeMaterial = GD.Load<ShaderMaterial>("res://StormworksMaterials//Wireframe.tres");
        }

        public void LoadFromXML(XElement LightElement)
        {
            XElement TransformElement = LightElement.Element("transform");
            //define position of light - refer to StormworksTransformConverter, but basically just creating a basis 
            Transform = StormworksTransformConverter.FromTransformElement(TransformElement);
            Name = LightElement.Attribute("id").Value;

            XElement ColorElement = LightElement.Element("color");
            // Take color as an overbright -- considering a brightness reduction factor at a later point.
            LightColor = new Color(float.Parse(ColorElement.Attribute("x")?.Value ?? "0"), float.Parse(ColorElement.Attribute("y")?.Value ?? "0"), float.Parse(ColorElement.Attribute("z")?.Value ?? "0"));

            // this gets a little odd, but the goal here is to color the wireframe material as the light
            MeshInstance3D RepresentitiveMesh = new MeshInstance3D();

            ShaderMaterial CustomColoredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
            CustomColoredWireframe.SetShaderParameter("albedo", LightColor);

            //set size of light to radius, need to see later what kind of effect this even has
            LightSize = float.Parse(LightElement.Attribute("radius")?.Value ?? "0");
                

            RepresentitiveMesh.Mesh = new SphereMesh()
            {
                Height = LightSize/2,
                Radius = LightSize /4,
                //attempt to reduce polys on mesh for sake of visiblity (wireframe texture gets crowded quickly)
                RadialSegments = 8,
                Rings = 4
            };
            RepresentitiveMesh.MaterialOverride = CustomColoredWireframe;
            AddChild(RepresentitiveMesh);  
        }

    }
}
    