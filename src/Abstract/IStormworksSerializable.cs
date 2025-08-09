using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;

namespace Mallet.src.Abstract
{
    public interface IStormworksSerializable {
        public XElement SerializeToXML();
        public string ElementType { get; set; }
    }
}
