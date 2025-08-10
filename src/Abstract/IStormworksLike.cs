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
        public string ElementType { get; set; }
        public SeasonalFlagType SeasonalFlag { get; set; }
        public XElement SerializeToXML();
        public void LoadFromXML(XElement element);
    }
}
