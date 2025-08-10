using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using static Godot.ENetConnection;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksSpotLight : SpotLight3D, IStormworksSerializable, IStormworksLoadable, IPropertyMenu
    {
        TileCacheGlobal globalData;
        ShaderMaterial WireframeMaterial;
        public event EventHandler LocalTransformChanged;
        public string ElementType { set; get; }
        public StormworksSpotLight()
        {
            SetNotifyLocalTransform(true);
            ElementType = "lights_spot";
        }
        public override void _Ready()
        {
            globalData = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
            WireframeMaterial = GD.Load<ShaderMaterial>("res://StormworksMaterials/Wireframe.tres");
        }
        public override void _Notification(int what)
        {
            if (what == NotificationLocalTransformChanged)
            {
                LocalTransformChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        public XElement SerializeToXML()
        {

        }

        public void LoadFromXML(XElement LightElement)
        {
            XElement TransformElement = LightElement.Element("transform");
            //define position of light - refer to StormworksTransformConverter, but basically just creating a basis 
            Transform = StormworksTransformConverter.FromTransformElement(TransformElement);
            Name = LightElement.Attribute("id").Value;

            float SpotRange = float.Parse(LightElement.Attribute("range")?.Value ?? "0");
            float SpotFOV = float.Parse(LightElement.Attribute("fov")?.Value ?? "0");

            XElement ColorElement = LightElement.Element("color");
            // Take color as an overbright -- considering a brightness reduction factor at a later point.
            LightColor = new Color(float.Parse(ColorElement.Attribute("x")?.Value ?? "0"), float.Parse(ColorElement.Attribute("y")?.Value ?? "0"), float.Parse(ColorElement.Attribute("z")?.Value ?? "0"));

            // this gets a little odd, but the goal here is to color the wireframe material as the light
            CreateLightRepresentation(LightColor, SpotRange, SpotFOV);

        }
        public void CreateLightRepresentation(Color color, float SpotRange, float SpotFOV)
        {
            MeshInstance3D RepresentitiveMesh = new MeshInstance3D();
            ShaderMaterial CustomColoredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
            CustomColoredWireframe.SetShaderParameter("albedo", color);

            RepresentitiveMesh.Mesh = new CylinderMesh()
            {
                Height = SpotRange,
                BottomRadius = 0,
                TopRadius = SpotFOV * 10,
                //attempt to reduce polys on mesh for sake of visiblity (wireframe texture gets crowded quickly)
                Rings = 4,
                RadialSegments = 8
            };
            RepresentitiveMesh.MaterialOverride = CustomColoredWireframe;
            AddChild(RepresentitiveMesh);
        }
        public void GetPropertyTree(TreeItem root)
        {

        }

    }
}
