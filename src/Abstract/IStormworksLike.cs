using Godot;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using System.Xml.Linq;

namespace Mallet.src.Abstract
{
    public interface IStormworksLike
    {
        public string ParentID { get; set; }
        public SeasonalFlagType SeasonalFlag { get; set; }
        public Transform3D Transform { get; set; }
        public Transform3D GlobalTransform { get; set; }
        public XElement SerializeToXML();
        public string ElementType { get; }
        public bool DefaultTransformSerialization { get; }
        public void LoadFromXML(XElement element);
    }
}
