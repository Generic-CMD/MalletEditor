using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Converters;
using Mallet.src.Enum;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Mallet.src.Classes.ObjectModels
{
    internal partial class SpotLightMeshRepresentation : CylinderMesh
    {
        //TODO: Might want to change this out for just a sphere, since really big spotlights can be accidentally selected(?).

        internal SpotLightMeshRepresentation(float lightRange,float spotFov)
        {
            Height = lightRange;
            BottomRadius = 0;
            TopRadius = spotFov * 10;
            //attempt to reduce polys on mesh for sake of visiblity (wireframe texture gets crowded quickly)
            Rings = 4;
            RadialSegments = 8;
            CapBottom = false;
            CapTop = false;

        }

    }
    public partial class StormworksSpotLight : SpotLight3D, IStormworksLike, ISelectable
    {

        ShaderMaterial WireframeMaterial;
        public event EventHandler LocalTransformChanged;
        public string ElementType { set; get; }
        public string ParentID { set; get; }
        public SeasonalFlagType SeasonalFlag { set; get; }
        public float LightRange { set; get; } = 0.2f;
        public float LightFOV { set; get; } = 2.0f;
        public bool IsSelectable { get; set; } = true;
        public Color Color { set; get; } = new Color(1, 1, 1, 1);
        private Node3D SubMesh { set; get; } 
        private Node3D SubCollider { set; get; }

        public StormworksSpotLight()
        {
            SetNotifyLocalTransform(true);
            ElementType = "lights_spot";
        }
        public override void _Ready()
        {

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
            return new XElement("light",
            new XAttribute("id", Name),
            ParentID != null ? new XAttribute("parent_id", ParentID) : null,
            SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)SeasonalFlag) : null,
            new XAttribute("range", LightRange),
            new XAttribute("fov", LightFOV),
            new XAttribute("texture", "graphics/ies/ies_default.txtr"),
            new XAttribute("is_render_halo", false),
                StormworksTransformConverter.ToTransformElement(this),
                new XElement("color",
                    new XAttribute("x", Color.R),
                    new XAttribute("y", Color.G),
                    new XAttribute("z", Color.B)
                )
            );
        }
        public CollisionShape3D CreateCollider()
        {
            if (SubCollider != null)
            {
                RemoveChild(SubCollider);
                SubCollider.QueueFree();
                SubCollider = null;
            }
            StaticBody3D StaticBody3D = new StaticBody3D();
            CollisionShape3D MeshCollider = new CollisionShape3D();
            CylinderMesh colliderShape = new SpotLightMeshRepresentation(LightRange,LightFOV);
            MeshCollider.RotateObjectLocal(new Vector3(1, 0, 0), Mathf.DegToRad(90));
            MeshCollider.Position = new Vector3(0, 0, LightRange / 2);
            MeshCollider.Shape = colliderShape.CreateTrimeshShape();
            StaticBody3D.AddChild(MeshCollider);
            AddChild(StaticBody3D);
            SubCollider = StaticBody3D;
            return MeshCollider;
        }
        public void LoadFromXML(XElement LightElement)
        {
            XElement TransformElement = LightElement.Element("transform");
            //define position of light - refer to StormworksTransformConverter, but basically just creating a basis 

            Name = LightElement.Attribute("id").Value;

            float range = float.Parse(LightElement.Attribute("range")?.Value ?? "0");
            float fov = float.Parse(LightElement.Attribute("fov")?.Value ?? "0");

            Transform = StormworksTransformConverter.FromTransformElement(TransformElement);

            XAttribute parent_id = LightElement.Attribute("parent_id");
            ParentID = parent_id?.Value ?? null;

            XAttribute seasonalFlagAttribute = LightElement.Attribute("seasonal_flags");
            SeasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);

            LightRange = range;
            LightFOV = fov;
            XElement ColorElement = LightElement.Element("color");
            // Take color as an overbright -- considering a brightness reduction factor at a later point.
            LightColor = new Color(float.Parse(ColorElement.Attribute("x")?.Value ?? "0"), float.Parse(ColorElement.Attribute("y")?.Value ?? "0"), float.Parse(ColorElement.Attribute("z")?.Value ?? "0"));

            CreateLightRepresentation();
            CreateCollider();
            UpdateLight();

        }

        public void UpdateLight()
        {
            //SpotRange = LightRange;
            //SpotAngle = Mathf.RadToDeg(LightFOV);
            //Color = LightColor;

        }
        public void CreateLightRepresentation()
        {
            if (SubMesh != null)
            {
                RemoveChild(SubMesh);
                SubMesh.QueueFree();
                SubMesh = null;
            }

            MeshInstance3D RepresentitiveMesh = new MeshInstance3D();
            ShaderMaterial CustomColoredWireframe = (ShaderMaterial)WireframeMaterial.Duplicate();
            CustomColoredWireframe.SetShaderParameter("albedo", LightColor);

            RepresentitiveMesh.Mesh = new SpotLightMeshRepresentation(LightRange,LightFOV);
            RepresentitiveMesh.MaterialOverride = CustomColoredWireframe;
            RepresentitiveMesh.RotateObjectLocal(new Vector3(1,0,0),Mathf.DegToRad(90));
            RepresentitiveMesh.Position = new Vector3(0,0,LightRange/2);
            SubMesh = RepresentitiveMesh;
            AddChild(RepresentitiveMesh);
        }
        public void GetPropertyTree(TreeItem root)
        {
            root.SetText(0, "Spot Light");

            TreeItem LightIdentifier = root.CreateChild();
            LightIdentifier.SetText(0, "ID");
            LightIdentifier.SetText(1, Name);
            LightIdentifier.SetEditable(1, true);

            TreeItem TreeRange = root.CreateChild();
            TreeRange.SetText(0, "Range");
            TreeRange.SetText(1, LightRange.ToString());
            TreeRange.SetEditable(1, true);

            TreeItem TreeFOV = root.CreateChild();
            TreeFOV.SetText(0, "FOV");
            TreeFOV.SetText(1, LightFOV.ToString());
            TreeFOV.SetEditable(1, true);

            TreeItem TreeColor = root.CreateChild();
            TreeColor.SetText(0, "Light Color");
            TreeColor.SetText(1, LightColor.ToHtml(false));

            TreeColor.SetEditable(1, true);
        }

        private enum SpotlightProperties
        {
            ID,
            Range,
            FOV,
            Color

        }
        private void RecreateLight()
        {
            CreateLightRepresentation();
            UpdateLight();
            CreateCollider();
        }
        public void HandleItemEdited(object editedItemObject, EventArgs _e)
        {
            
            var TreeEdited = editedItemObject as TreeItem;
            var TextValue = TreeEdited.GetText(1);
            var EditedID = TreeEdited.GetIndex();

            switch (EditedID) {
                case (int)SpotlightProperties.ID:
                    Name = TextValue;
                    break;
                case (int)SpotlightProperties.Range:
                    LightRange = float.Parse(TextValue);
                    break;
                case (int)SpotlightProperties.FOV:
                    LightFOV = float.Parse(TextValue);
                    break;
                case (int)SpotlightProperties.Color:
                    if (Color.HtmlIsValid(TextValue))
                    {
                        LightColor = Color.FromHtml(TextValue);
                    }
                    else
                    {
                        TreeEdited.SetText(1, LightColor.ToHtml(false));
                    }

                    break;
            }
            RecreateLight();


        }

    }
}
