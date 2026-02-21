using System;
using System.Globalization;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Enum;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksMissionZone :
        GenericStormworksObject,
        IStormworksLike,
        IStormworksLoadable<StormworksMissionZone>,
        ISelectable
    {
        #region IStormworksLike Properties Implementation
        public string ElementType { get; } = "mission_zones";
        public string ParentId { get; set; }
        public string Id { get; set; }
        public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
        public bool DefaultTransformSerialization { get; } = true;
        public StormworksLoadable LoadableContainer { get; set; }
        public bool IsInAsset { get; set; }
        public string AssetName { get; set; }
        #endregion

        #region ISelectable Properties Implementation
        public bool IsSelectable { get; set; } = true;
        public event EventHandler LocalTransformChanged;
        public override void _Notification(int what)
        {
            if (what == NotificationLocalTransformChanged)
                LocalTransformChanged?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        private StormworksMissionZone()
        {
            AddToGroup(ElementType);
        }

        public float AudioReverbGain { get; set; }
        public float AudioReverbAmount { get; set; }

        public Vector3 Size { get; set; }

   
        public Vector3 OuterScale { get; set; } = Vector3.One;
        public Vector3 OuterOffset { get; set; }

        public XElement SerializeToXML()
        {
            var element = new XElement("zone");
            element.Add(
                AudioReverbGain != 0 ? new XAttribute("audio_reverb_gain", AudioReverbGain) : null,
                AudioReverbAmount != 0 ? new XAttribute("audio_reverb_amount", AudioReverbAmount) : null
            );

            var sizeEl = new XElement("size");
            if (Size.X != 0) sizeEl.Add(new XAttribute("x", Size.X.ToString()));
            if (Size.Y != 0) sizeEl.Add(new XAttribute("y", Size.Y.ToString()));
            if (Size.Z != 0) sizeEl.Add(new XAttribute("z", Size.Z.ToString()));
            element.Add(sizeEl);

            var outerScaleEl = new XElement("outer_scale");
            if (OuterScale.X != 1) outerScaleEl.Add(new XAttribute("x", OuterScale.X.ToString()));
            if (OuterScale.Y != 1) outerScaleEl.Add(new XAttribute("y", OuterScale.Y.ToString()));
            if (OuterScale.Z != 1) outerScaleEl.Add(new XAttribute("z", OuterScale.Z.ToString()));
            element.Add(outerScaleEl);

            var outerOffsetEl = new XElement("outer_offset");
            if (OuterOffset.X != 0) outerOffsetEl.Add(new XAttribute("x", OuterOffset.X.ToString()));
            if (OuterOffset.Y != 0) outerOffsetEl.Add(new XAttribute("y", OuterOffset.Y.ToString()));
            if (OuterOffset.Z != 0) outerOffsetEl.Add(new XAttribute("z", OuterOffset.Z.ToString()));
            element.Add(outerOffsetEl);

            return element;
        }

        public static StormworksMissionZone LoadFromXML(XElement xml)
        {
            var sizeEl = xml.Element("size");
            var outerScaleEl = xml.Element("outer_scale");
            var outerOffsetEl = xml.Element("outer_offset");

            var newElement = new StormworksMissionZone()
            {
                Id = xml.Attribute("id").Value,
                ParentId = xml.Attribute("parent_id")?.Value ?? null,
                AudioReverbGain = float.Parse(xml.Attribute("audio_reverb_gain")?.Value ?? "0"),
                AudioReverbAmount = float.Parse(xml.Attribute("audio_reverb_amount")?.Value ?? "0"),
                Size = ParseVec3(sizeEl),
                OuterScale = ParseVec3(outerScaleEl, Vector3.One),
                OuterOffset = ParseVec3(outerOffsetEl),
            };
            newElement.Mesh = CreateObjectRepresentitive(newElement.Size, "res://src/EditorMaterials/MissionZoneMaterial.tres");
            newElement.PositionObject(xml.Element("transform"));
            return newElement;
        }

        private static Vector3 ParseVec3(XElement el, Vector3? fallback = null)
        {
            if (el == null) return fallback ?? Vector3.Zero;
            return new Vector3(
                float.Parse(el.Attribute("x")?.Value ?? (fallback?.X ?? 0).ToString()),
                float.Parse(el.Attribute("y")?.Value ?? (fallback?.Y ?? 0).ToString()),
                float.Parse(el.Attribute("z")?.Value ?? (fallback?.Z ?? 0).ToString())
            );
        }

        public PropertyExtensionGroup GetMenuExtension()
        {
            return new PropertyExtensionGroup(
                new MissionZonePropertyExtension(this)
            );
        }
    }
}
