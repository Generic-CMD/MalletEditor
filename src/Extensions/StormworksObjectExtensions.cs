using Godot;
using Mallet.src.Abstract;

namespace Mallet.src.Extensions
{
	public static class StormworksObjectExtensions
	{
		/// <summary>
		/// Parents the IStormworksLike <paramref name="child"/> to this object, setting the appropriate data on the object.<br/>
		/// This should be used when instancing new objects and parenting them to objects (phys).
		/// </summary>
		/// <param name="child"></param>
		public static void AddStormworksObject(this IStormworksLike parent, IStormworksLike child)
		{
			parent.TileContainer.SetSerializationData(child);
			parent.AddChild((Node)child);
		}
	}
}
