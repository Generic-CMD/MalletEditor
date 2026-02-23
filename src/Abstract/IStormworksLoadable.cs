using System.Xml.Linq;

namespace Mallet.src.Abstract
{
	public interface IStormworksLoadable<T> where T : IStormworksLike
	{
		public static abstract T LoadFromXML(XElement xml);
	}
}
