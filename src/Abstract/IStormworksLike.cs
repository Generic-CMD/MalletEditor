using Godot;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using System.Xml.Linq;

namespace Mallet.src.Abstract
{
	public interface IStormworksLike : INode3D, ISelectable
	{
		public string Id { get; set; }
		public string ParentId { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; }
		public string ElementType { get; }
		public bool DefaultTransformSerialization { get; }
		public XElement SerializeToXML();
		//This should only be set by the object instanciator
		public StormworksLoadable LoadableContainer { get; set; }
	}
}
