using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mallet.src.Classes.Mesh;
using Mallet.src.Extensions;
using Mallet.src.Exceptions;
using Mallet.src.Enum;

namespace Mallet.src.Converters
{
    public static class StormworksMeshConverter
    {
        private static readonly string MeshMarker = "mesh";
        
        public static ArrayMesh FromFile(string filename)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(filename);
            var fs = File.OpenRead(filename);
            return FromFile(fs);
        }
        public static ArrayMesh FromFile(Stream fileStream)
        {
            //TODO: use overloading instead of function chaining
            //TODO: Make typecasts based on Convert class.
            ArgumentNullException.ThrowIfNull(fileStream, nameof(fileStream));
            var positions = new List<Vector3>();
            var colors = new List<Color>();
            var normals = new List<Vector3>();

            var indices = new List<int>();
            var subMeshes = new List<StormworksSubMesh>();
            using (BinaryReader reader = new BinaryReader(fileStream))
            {
                char[] fileMarker = reader.ReadChars(4);

                if (!fileMarker.SequenceEqual(MeshMarker.ToCharArray()))
                {
                    throw new IncorrectFormatException(MeshMarker);
                }
                //Seek past Header0 and Header1
                reader.BaseStream.Seek(4, SeekOrigin.Current);
                UInt16 vertexCount = reader.ReadUInt16();
                //Seek past header3 and Header4
                reader.BaseStream.Seek(4, SeekOrigin.Current);

                //Build Verticies
                for (int _ = 0; _ < vertexCount; _++)
                {
                    positions.Add(reader.ReadVector3());
                    colors.Add(reader.ReadColor());
                    normals.Add(reader.ReadVector3());
                }

                //Build indices
                UInt32 indexCount = reader.ReadUInt32();
                for (int _ = 0; _ < indexCount; _++)
                {
                    UInt16 index = reader.ReadUInt16();
                    
                    if (index > vertexCount)
                    {
                        throw new CorruptFormatException(MeshMarker,$"Mesh Index out of Bounds, {index} > {vertexCount}");
                    }
                    indices.Add((int)index);
                }
                //Build submeshes
                UInt16 subMeshCount = reader.ReadUInt16();
                subMeshes = new List<StormworksSubMesh>();

                for (int _ = 0; _ < subMeshCount; _++)
                {
                    UInt32 indexBufferStart = reader.ReadUInt32();
                    UInt32 indexBufferLength = reader.ReadUInt32();

                    if ((float)indexBufferLength / 3 % 1 != 0)
                    {
                        throw new CorruptFormatException(MeshMarker,$"index buffer length: {indexBufferLength} is not divisible by 3.");
                    }

                    //Header 2
                    reader.BaseStream.Seek(2, SeekOrigin.Current);

                    UInt16 shaderId = reader.ReadUInt16();
                    ShaderType? shader = (ShaderType)shaderId;
                    if (!shader.HasValue)
                    {
                        throw new CorruptFormatException(MeshMarker,$"ShaderId ${shaderId} was invalid.");
                    }

                    //Misc headers
                    reader.BaseStream.Seek(4 * 3 + 4 * 3 + 2, SeekOrigin.Current);

                    UInt16 nameLengthBytes = reader.ReadUInt16();
                    if (nameLengthBytes > 1000)
                    {
                        throw new CorruptFormatException(MeshMarker,$"Submesh name length corrupt. Length {nameLengthBytes}");
                    }

                    char[] nameBytes = reader.ReadChars(nameLengthBytes);
                    string name = new string(nameBytes);

                    //Header 8
                    reader.BaseStream.Seek(4 * 3, SeekOrigin.Current);
                    subMeshes.Add(new StormworksSubMesh(name,nameLengthBytes,(ShaderType)shader,indexBufferStart,indexBufferLength));
                }
            }
            int[] indicesArray = indices.ToArray();
            ArrayMesh arrayMesh = new ArrayMesh();
            foreach (var subMesh in subMeshes)
            {
                Godot.Collections.Array subMeshData = [];
                subMeshData.Resize((int)Mesh.ArrayType.Max);
                var indicesSlice = indicesArray.Skip((int)subMesh.IndexBufferStart).Take((int)subMesh.IndexBufferLength);
                var subMeshPositions = new List<Vector3>();
                var subMeshNormals = new List<Vector3>();
                var subMeshColors = new List<Color>();
                foreach (int index in indicesSlice)
                {
                    Vector3 modifiedPosition = positions[index];
                    Vector3 modifiedNormals = normals[index];

                    //modifiedPosition *= -1;
                    ////modifiedNormals *= -1;

                    subMeshPositions.Add(modifiedPosition);
                    subMeshNormals.Add(modifiedNormals);
                    subMeshColors.Add(colors[index]);
                }
                //Todo: see if indices effect this..
                subMeshData[(int)Mesh.ArrayType.Vertex] = subMeshPositions.ToArray();
                subMeshData[(int)Mesh.ArrayType.Normal] = subMeshNormals.ToArray();
                subMeshData[(int)Mesh.ArrayType.Color] = subMeshColors.ToArray();
                int surfaceId = arrayMesh.GetSurfaceCount();
                arrayMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, subMeshData);
                //yes I know this is bad.
                //However Shader is garunteed good (hopefully) since we check if it has value.
                //We can use ResourcePreloader on editor scene load to make sure this isnt as bad as it is here.
                Material material = (Material)GD.Load($"res://StormworksMaterials/{subMesh.Shader.ToString()}.tres");
                arrayMesh.SurfaceSetMaterial(surfaceId, material);
                arrayMesh.SurfaceSetName(surfaceId, subMesh.Name);
            }
            return arrayMesh;
        }
    }
}
