using Godot;
using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mallet.src.Abstract
{
    public interface IStormworksLike
    {
        public string ParentID { get; set; }
        public SeasonalFlagType SeasonalFlag { get; set; }
        //These are properties of Node3D but its easier to put them here instead of casting, probably better practice too.
        public Transform3D Transform { get; set; }
        public Transform3D GlobalTransform { get; set; }
        public XElement SerializeToXML();
        public string ElementType { get; }
        public bool DefaultTransformSerialization { get; }
        public void LoadFromXML(XElement element);
    }
}
