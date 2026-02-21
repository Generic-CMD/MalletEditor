using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Enum;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksAudioLogic :
        GenericStormworksObject,
        IStormworksLike,
        IStormworksLoadable<StormworksAudioLogic>,
        ISelectable
    {
        #region IStormworksLike Properties Implementation
        public string ElementType { get; } = "audio_logic_nodes";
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

        private StormworksAudioLogic()
        {
            AddToGroup(ElementType);
        }

        public string StartFilename { get; set; }
        public string LoopFilename { get; set; }
        public string EndFilename { get; set; }
        public float RangeInner { get; set; }
        public float RangeOuter { get; set; }
        public float AudioGain { get; set; }
        public bool AudioUnderwaterAffected { get; set; }
        public int PlayDuration { get; set; }

        public XElement SerializeToXML()
        {
            var element = new XElement("logic");
            element.Add(
                StartFilename != null ? new XAttribute("start_filename", StartFilename) : null,
                LoopFilename != null ? new XAttribute("loop_filename", LoopFilename) : null,
                EndFilename != null ? new XAttribute("end_filename", EndFilename) : null,
                RangeInner != 0 ? new XAttribute("range_inner", RangeInner) : null,
                RangeOuter != 0 ? new XAttribute("range_outer", RangeOuter) : null,
                AudioGain != 0 ? new XAttribute("audio_gain", AudioGain) : null,
                AudioUnderwaterAffected != false ? new XAttribute("audio_underwater_affected", AudioUnderwaterAffected) : null,
                PlayDuration != 0 ? new XAttribute("play_duration", PlayDuration) : null
            );
            return element;
        }

        public static StormworksAudioLogic LoadFromXML(XElement xml)
        {
            var newElement = new StormworksAudioLogic()
            {
                Id = xml.Attribute("id").Value,
                ParentId = xml.Attribute("parent_id")?.Value ?? null,
                StartFilename = xml.Attribute("start_filename")?.Value,
                LoopFilename = xml.Attribute("loop_filename")?.Value,
                EndFilename = xml.Attribute("end_filename")?.Value,
                RangeInner = float.Parse(xml.Attribute("range_inner")?.Value ?? "0"),
                RangeOuter = float.Parse(xml.Attribute("range_outer")?.Value ?? "0"),
                AudioGain = float.Parse(xml.Attribute("audio_gain")?.Value ?? "0"),
                AudioUnderwaterAffected = bool.Parse(xml.Attribute("audio_underwater_affected")?.Value ?? "false"),
                PlayDuration = int.Parse(xml.Attribute("play_duration")?.Value ?? "0"),
            };
            newElement.Mesh = CreateLogicRepresentitive(0.5f, "res://src/EditorMaterials/AudioLogicMaterial.tres");
            newElement.PositionObject(xml.Element("transform"));
            return newElement;
        }

        public PropertyExtensionGroup GetMenuExtension()
        {
            return new PropertyExtensionGroup(
                new AudioLogicPropertyExtension(this)
            );
        }
    }
}
