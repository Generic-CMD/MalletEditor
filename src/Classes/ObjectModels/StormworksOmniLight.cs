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
    internal partial class OmniLightRepresentationMesh : SphereMesh
    {
        //Originally i was going to reuse this for the collider but then I didnt so here it stays.
        internal OmniLightRepresentationMesh(float radius)
        {
            Height = radius / 4;
            Radius = radius / 8;
            RadialSegments = 8;
            Rings = 4;
        }
    }
    public partial class StormworksOmniLight : OmniLight3D, IStormworksLike, ISelectable
    {

        ShaderMaterial WireframeMaterial;
        public event EventHandler LocalTransformChanged;
        public string ElementType { set; get; }
        private Node3D LightRep { get; set; }
        private Node3D ColInter { get; set; }
        public string ParentID { set; get; }
        public SeasonalFlagType SeasonalFlag { set; get; }
        public float Radius { get; set; } = 1.0f;
        public string ID { get; set; }
        public Color Color { get; set; } = new Color(1, 1, 1, 1);
        public bool IsSelectable { get; set; } = true;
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
                SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)SeasonalFlag) : null,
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
            WireframeMaterial = GD.Load<ShaderMaterial>("res://StormworksMaterials//Wireframe.tres");
        }

        public CollisionShape3D CreateCollider()
        {
            if (ColInter != null)
            {
                RemoveChild(ColInter);
                ColInter.QueueFree();
                ColInter = null;
            }
            SphereShape3D colliderShape = new SphereShape3D()
            {
                Radius = Radius/8
            };
            CollisionShape3D collider = new CollisionShape3D();
            collider.Shape = colliderShape;
            StaticBody3D StaticBody3D = new StaticBody3D();
            AddChild(StaticBody3D);
            StaticBody3D.AddChild(collider);
            ColInter = StaticBody3D;
            return collider;
        }
        public MeshInstance3D CreateLightRepresenation()
        {
            if (LightRep != null)
            {
                RemoveChild(LightRep);
                LightRep.QueueFree();
                LightRep = null;
            }
            MeshInstance3D RepresentitiveMesh = new MeshInstance3D();
            
            ShaderMaterial CustomColoredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
            CustomColoredWireframe.SetShaderParameter("albedo", Color);      
            RepresentitiveMesh.Mesh = new OmniLightRepresentationMesh(Radius);
            RepresentitiveMesh.MaterialOverride = CustomColoredWireframe;
            AddChild(RepresentitiveMesh);
            LightRep = RepresentitiveMesh;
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
            Radius = float.Parse(LightElement.Attribute("radius")?.Value ?? "0");

            XElement ColorElement = LightElement.Element("color");
            // Take color as an overbright -- considering a brightness reduction factor at a later point.

            LightColor = new Color(float.Parse(ColorElement.Attribute("x")?.Value ?? "0"), float.Parse(ColorElement.Attribute("y")?.Value ?? "0"), float.Parse(ColorElement.Attribute("z")?.Value ?? "0"));
            Color = LightColor;
            CreateLightRepresenation();
            CreateCollider();
            UpdateLight();
        }
        public void GetPropertyTree(TreeItem root)
        {
            root.SetText(0, "Omni Light");

            TreeItem LightIdentifier = root.CreateChild();
            LightIdentifier.SetText(0, "ID");
            LightIdentifier.SetText(1, Name);
            LightIdentifier.SetEditable(1, true);

            TreeItem TreeRadius = root.CreateChild();
            TreeRadius.SetText(0, "Radius");
            TreeRadius.SetText(1, Radius.ToString());
            TreeRadius.SetEditable(1, true);

            TreeItem TreeColor = root.CreateChild();
            TreeColor.SetText(0, "Color");
            TreeColor.SetText(1, Color.ToHtml());
            TreeColor.SetEditable(1, true);

            TreeItem TreeParentID = root.CreateChild();
            TreeParentID.SetText(0, "Parent ID");
            TreeParentID.SetText(1, ParentID);
            TreeParentID.SetEditable(1, true);
        }
        private enum OmnilightProperties
        {
            id,
            radius,
            color,
            parentid
        }
        public void UpdateLight()
        {
            LightColor = Color;
            OmniRange = Radius/8;
        }
        private void RecreateLight()
        {
            CreateLightRepresenation();
            UpdateLight();
            CreateCollider();
        }
        public void HandleItemEdited(object editedItemObject, EventArgs _e)
        {
            var TreeEdited = editedItemObject as TreeItem;
            var EditedText = TreeEdited.GetText(1);
            var TreeID = TreeEdited.GetIndex();

            switch (TreeID)
            {
                case (int)OmnilightProperties.id:
                    Name = EditedText;
                    break;
                case (int)OmnilightProperties.radius:
                    Radius = float.Parse(EditedText);
                    break;
                case (int)OmnilightProperties.color:
                    if (Color.HtmlIsValid(EditedText))
                    {
                        Color = Color.FromHtml(EditedText);
                    }
                    else
                    {
                        TreeEdited.SetText(1, LightColor.ToHtml(false));
                    }

                    break;
                case (int)OmnilightProperties.parentid:
                    ParentID = EditedText;
                    break;

            }
            RecreateLight();
        }

    }
}
    