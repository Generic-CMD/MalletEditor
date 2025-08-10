using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Enum;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksOmniLight : OmniLight3D, IStormworksLike, ISelectable
    {
        TileCacheGlobal globalData;
        ShaderMaterial WireframeMaterial;
        public event EventHandler LocalTransformChanged;
        public string ElementType { set; get; }
        public string ParentID { set; get; }
        public SeasonalFlagType SeasonalFlag { set; get; }

        public float Radius {get; set;}
        public string ID { get; set; }
        public Color Color { get; set;}
        public override void _Notification(int what)
        {
            if (what == NotificationLocalTransformChanged)
            {
                LocalTransformChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        public StormworksOmniLight()
        {
            SetNotifyLocalTransform(true);
            ElementType = "lights_omni";
        }
        public XElement SerializeToXML()
        {
            return new XElement("light",
                new XAttribute("id", Name),
                new XAttribute("radius", Radius),
                new XAttribute("is_render_halo", false),
                ParentID != null ? new XAttribute("parent_id", ParentID) : null,
                SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", SeasonalFlag) : null,
                StormworksTransformConverter.ToTransformElement(this),
                new XElement("color",
                    new XAttribute("x", Color.R),
                    new XAttribute("y", Color.G),
                    new XAttribute("z", Color.B)
                )
            );
        }
        public override void _Ready()
        {
            globalData = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
            WireframeMaterial = GD.Load<ShaderMaterial>("res://StormworksMaterials//Wireframe.tres");
        }
        public MeshInstance3D CreateLightRepresenation(float radius, Color MeshColor)
        {
            MeshInstance3D RepresentitiveMesh = new MeshInstance3D();

            ShaderMaterial CustomColoredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
            CustomColoredWireframe.SetShaderParameter("albedo", MeshColor);

            //set size of light to radius, need to see later what kind of effect this even has
            

            Radius = radius;

            RepresentitiveMesh.Mesh = new SphereMesh()
            {
                Height = radius / 2,
                Radius = radius / 4,
                //attempt to reduce polys on mesh for sake of visiblity (wireframe texture gets crowded quickly)
                RadialSegments = 8,
                Rings = 4
            };
            RepresentitiveMesh.MaterialOverride = CustomColoredWireframe;
            AddChild(RepresentitiveMesh);
            return RepresentitiveMesh;
        }
        public void LoadFromXML(XElement LightElement)
        {
            XElement TransformElement = LightElement.Element("transform");
            
            Transform = StormworksTransformConverter.FromTransformElement(TransformElement);
            Name = LightElement.Attribute("id").Value;

            XAttribute parent_id = LightElement.Attribute("parent_id");
            ParentID = parent_id?.Value ?? null;

            XAttribute seasonalFlagAttribute = LightElement.Attribute("seasonal_flags");
            SeasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

            ID = Name;
            LightSize = float.Parse(LightElement.Attribute("radius")?.Value ?? "0");
            XElement ColorElement = LightElement.Element("color");
            // Take color as an overbright -- considering a brightness reduction factor at a later point.

            LightColor = new Color(float.Parse(ColorElement.Attribute("x")?.Value ?? "0"), float.Parse(ColorElement.Attribute("y")?.Value ?? "0"), float.Parse(ColorElement.Attribute("z")?.Value ?? "0"));
            Color = LightColor;
            var LightMesh = CreateLightRepresenation(LightSize, LightColor);
           
        }
        public void GetPropertyTree(TreeItem root)
        {

        }

    }
}
    