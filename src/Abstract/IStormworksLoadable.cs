using System.Xml.Linq;

namespace Mallet.src.Abstract
{
    public interface IStormworksLoadable
    {
        public void LoadFromXML(XElement element);
    }
}
