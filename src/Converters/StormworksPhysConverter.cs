using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mallet.src.Exceptions;
using Mallet.src.Extensions;

namespace Mallet.src.Converters
{
    public static class StormworksPhysConverter
    {
        private static readonly char[] PhysMarker = ['p', 'h', 'y', 's'];
        public static ArrayMesh FromFile(string filename)
        {
            FileStream fs = File.OpenRead(filename);
            return FromFile(fs);
        }
        public static ArrayMesh FromFile(FileStream fs)
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            using (BinaryReader binaryReader = new BinaryReader(fs))
            {
                char[] fileTypeMarker = binaryReader.ReadChars(4);
                if (!fileTypeMarker.SequenceEqual(PhysMarker))
                {
                    throw new IncorrectFormatException(new string(PhysMarker));
                }

                //Header 0
                binaryReader.BaseStream.Seek(2, SeekOrigin.Current);

                UInt16 subMeshCount = binaryReader.ReadUInt16();

                for (int _ = 0; _ < subMeshCount; _++)
                {
                    UInt16 vertexCount = binaryReader.ReadUInt16();
                    for (int _v = 0; _v < vertexCount; _v++)
                    {
                        vertices.Add(binaryReader.ReadVector3());
                    }

                    UInt16 indexCount = binaryReader.ReadUInt16();
                    for (int _i = 0; _i < indexCount; _i++)
                    {
                        int index = (int)binaryReader.ReadUInt32();
                        if (index > vertexCount)
                        {
                            throw new CorruptFormatException($"Invalid index ({index} > {vertexCount}) for phys.");
                        }
                        indices.Add(index);
                    }
                }
            }
            ArrayMesh mesh = new ArrayMesh();
            Godot.Collections.Array meshData = [];
            meshData.Resize((int)Mesh.ArrayType.Max);

            meshData[(int)Mesh.ArrayType.Vertex] = vertices.ToArray();
            if (indices.Count > 0)
            {
                meshData[(int)Mesh.ArrayType.Index] = indices.ToArray();
            }
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, meshData);
            Material material = (Material)GD.Load("res://StormworksMaterials/Wireframe.tres");
            mesh.SurfaceSetMaterial(0, material);
            return mesh;
        }
    }
}
