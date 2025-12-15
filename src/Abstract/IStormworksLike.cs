using Godot;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using System.Xml.Linq;

namespace Mallet.src.Abstract
{
	public interface IStormworksLike : INode3D, ISelectable
	{
		/// <summary>
		/// The <c>id</c> attribute in the XML, used for logic functionality.
		/// </summary>
		public string Id { get; set; }
		/// <summary>
		/// The <c>parent_id</c> attribute in the XML, used for logic functionality.
		/// </summary>
		public string ParentId { get; set; }
		/// <summary>
		/// The seasonal flag for the object
		/// </summary>
		/// <remarks>
		/// Implementors should use <see cref="SeasonalFlagType.None"/> as the default value.
		/// </remarks>
		public SeasonalFlagType SeasonalFlag { get; set; }
		/// <summary>
		/// The xml "group" this object is apart of. ex: "fires"
		/// </summary>
		//TODO: Maybe this should be a static on StormworksLoadable?
		public string ElementType { get; }
		/// <summary>
		/// Defines if the object should be given a transform element by the serializer.
		/// </summary>
		public bool DefaultTransformSerialization { get; }
		/// <summary>
		/// Serializes the object into an XML element
		/// </summary>
		/// <remarks>
		/// StormworksLoadable takes care of serializing the default elements of this interface.
		/// I.E: Ids and SeasonalFlag
		/// </remarks>
		/// <returns>XElement of the object</returns>
		public XElement SerializeToXML();
		/// <summary>
		/// The StormworksLoadable that contains this object.
		/// </summary>
		/// <remarks>
		/// This should only be set by the instanciator (I.E: <c>StormworksLoadable</c>)
		/// </remarks>
		public StormworksLoadable LoadableContainer { get; set; }
		/// <summary>
		/// If this object belongs to an asset
		/// </summary>
		//public bool IsInAsset {  get; set; }
		/////<summary>
		///// Asset this object belongs to
		///// </summary>
		//public string AssetName {  get; set; }

	}
}
