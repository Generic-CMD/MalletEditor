using Godot;

namespace Mallet.src.Abstract
{
	public interface IStormworksLight
	{
		//Implementations should make the set field private
		public Color Color { get; set; }
		void SetColor(Color color);
	}
}
