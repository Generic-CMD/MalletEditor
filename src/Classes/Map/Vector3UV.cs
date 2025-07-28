using Godot;

namespace Mallet.src.Classes.Map
{
    public readonly struct Vector3UV(Vector3 vector, Vector2 uv)
    {
        public readonly Vector3 Vector { get; } = vector;
        public readonly Vector2 UV { get; } = uv;
    }
}
