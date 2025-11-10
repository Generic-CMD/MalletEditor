using Godot;

namespace Mallet.src.Abstract
{
	public interface IStormworksLight
	{
		public Color LightColor { get; set; }
		/// <summary>
		/// Sets the color for the light, updating representations where necessary.
		/// </summary>
		/// <remarks>
		/// Implementing classes should use the <c>new</c> keyword to hide the Light3D.SetColor() method.
		/// </remarks>
		/// <param name="color"></param>
		void SetColor(Color color);
	}
}
