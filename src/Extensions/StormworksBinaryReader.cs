using Godot;
using System.IO;

namespace Mallet.src.Extensions
{
    public static class StormworksBinaryReader
    {
        public static Vector3 ReadVector3(this BinaryReader reader)
        {
            float x = reader.ReadSingle();
            float y = reader.ReadSingle();
            float z = reader.ReadSingle();
            return new Vector3(x, y, z);
        }
        public static Color ReadColor(this BinaryReader reader)
        {
            float red = (float)reader.ReadByte() / 255;
            float green = (float)reader.ReadByte() / 255;
            float blue = (float)reader.ReadByte() / 255;
            float alpha = (float)reader.ReadByte() / 255;
            return new Color(red, green, blue, alpha);
        }
    }
}
