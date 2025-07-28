using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mallet.src.Abstract
{
    interface IStormworksSerializable {
        public void SerializeToXML(XmlDocument tileXml);
    }
}
