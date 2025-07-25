/*using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using Mallet.src.Abstract;
using System.Linq;
using Mallet.src.Extensions;
using Mallet.src.Exceptions;


*//*struct StormworksSubMesh
{
    public StormworksSubMesh(string name, UInt16 nameLengthBytes, ShaderType shaderId, UInt32 indexBufferStart, UInt32 indexBufferLength)
    {
        Name = name;
        NameLengthBytes = nameLengthBytes;
        ShaderId = shaderId;
        IndexBufferStart = indexBufferStart;
        IndexBufferLength = indexBufferLength;
    }
    public string Name { get; }
    public UInt16 NameLengthBytes { get; }
    public ShaderType ShaderId { get; }
    public UInt32 IndexBufferStart { get; }
    public UInt32 IndexBufferLength { get; }
}*//*
struct StormworksVertexRecord
{
    public StormworksVertexRecord(Vector3 position, Color color, Vector3 normal) {
        Position = position;
        Color = color;
        Normal = normal;
    }
    public Vector3 Position { get; }
    public Color Color { get; }
    public Vector3 Normal { get; }
}

public partial class StormworksMeshOLD : MeshInstance3D, IStormworksSerializable
{
    private static readonly char[] MeshMarker = ['m', 'e', 's', 'h'];
    public StormworksMeshOLD()
    {
        Mesh = new PlaceholderMesh();
    }
    static private StormworksVertexRecord buildVertexRecord(BinaryReader reader)
    {

        Vector3 position = reader.ReadVector3();
        Color color = reader.ReadColor();
        Vector3 normal = reader.ReadVector3();

        return new StormworksVertexRecord(position, color, normal);
    }
    static private (List<Vector3> positions, List<Color> colors, List<Vector3> normals) BuildVerticies(BinaryReader reader,UInt16 vertexCount)
    {
        List<Vector3> positions = new List<Vector3>();
        List<Color> colors = new List<Color>();
        List<Vector3> normals = new List<Vector3>();
        for (int i = 0; i < vertexCount; i++) //0..vertexCount
        {
            StormworksVertexRecord vertexRecord = buildVertexRecord(reader);
            positions.Add(vertexRecord.Position);
            colors.Add(vertexRecord.Color);
            normals.Add(vertexRecord.Normal);
        }
        return (positions, colors, normals);
    }
    private List<int> BuildIndices(BinaryReader reader, UInt32 indexCount, UInt16 vertexCount)
    {
        List<int> indices = new List<int>();
        for (int i = 0; i < indexCount; i++)
        {
            UInt16 index = reader.ReadUInt16();
            if (index > vertexCount)
            {
                throw new CorruptMeshException($"Mesh Index out of Bounds, {index} > {vertexCount}");
            }
            indices.Add(index);
        }
        return indices;
    }
    private StormworksSubMesh BuildSubMesh(BinaryReader reader)
    {
        UInt32 indexBufferStart = reader.ReadUInt32();
        UInt32 indexBufferLength = reader.ReadUInt32();
        
        if ((float)indexBufferLength/3 % 1 != 0)
        {
            throw new CorruptMeshException($"index buffer length: {indexBufferLength} is not divisible by 3.");
        }

        //Header 2
        reader.BaseStream.Seek(2, SeekOrigin.Current);

        UInt16 shaderId = reader.ReadUInt16();
        ShaderType? shader = (ShaderType)shaderId;
        if (!shader.HasValue)
        {
            throw new CorruptMeshException($"ShaderId ${shaderId} was invalid.");
        }
        //Misc headers
        reader.BaseStream.Seek(4 * 3 + 4 * 3 + 2, SeekOrigin.Current);

        UInt16 nameLengthBytes = reader.ReadUInt16();
        if (nameLengthBytes > 1000)
        {
            throw new CorruptMeshException($"Submesh name length corrupt. Length {nameLengthBytes}");
        }

        char[] nameBytes = reader.ReadChars(nameLengthBytes);
        string name = new string(nameBytes);

        //header 8
        reader.BaseStream.Seek(4 * 3, SeekOrigin.Current);
        return new StormworksSubMesh(name,nameLengthBytes,(ShaderType)shader,indexBufferStart,indexBufferLength);
    }
    private List<StormworksSubMesh> BuildSubMeshes(BinaryReader reader, UInt32 subMeshCount, UInt32 indexCount)
    {
        List<StormworksSubMesh> subMeshes = new List<StormworksSubMesh>();
        for (int i = 0; i < subMeshCount; i++)
        {
            StormworksSubMesh subMesh = BuildSubMesh(reader);
            if (subMesh.IndexBufferStart > indexCount)
            {
                throw new CorruptMeshException($"subMesh {i}'s indexBuffer starts out of bounds {subMesh.IndexBufferStart} > {indexCount}");
            }
            if (subMesh.IndexBufferStart + subMesh.IndexBufferLength > indexCount)
            {
                throw new CorruptMeshException($"subMesh {i}'s indexBuffer runs out of bounds \n ({subMesh.IndexBufferStart} + {subMesh.IndexBufferLength} = {subMesh.IndexBufferStart+subMesh.IndexBufferLength} > {indexCount})");
            }
            subMeshes.Add(subMesh);
        }
        return subMeshes;
    }
    public void InitializeFromMeshFileStream(FileStream stream)
    {
        BinaryReader reader = new BinaryReader(stream,System.Text.Encoding.ASCII);
        
        char[] fileTypeMarker = reader.ReadChars(4);
        if (!fileTypeMarker.SequenceEqual(fileTypeMarker))
        {
            throw new NotAStormworksMeshException();
        }

        //Seek past Header0 and Header1
        reader.BaseStream.Seek(4,SeekOrigin.Current);
        UInt16 vertexCount = reader.ReadUInt16();
        //Seek past Header3 and Header4
        reader.BaseStream.Seek(4, SeekOrigin.Current);

        (List<Vector3> positions, List<Color> colors, List<Vector3> normals) = BuildVerticies(reader, vertexCount);

        UInt32 indexCount = reader.ReadUInt32();
        List<int> indices = BuildIndices(reader,indexCount,vertexCount);
        int[] indicesArray = indices.ToArray();

        UInt32 subMeshCount = (UInt32)reader.ReadUInt16();
        List<StormworksSubMesh> subMeshes = BuildSubMeshes(reader,subMeshCount,indexCount);

        ArrayMesh arrayMesh = new ArrayMesh();

        foreach (StormworksSubMesh subMesh in subMeshes)
        {
            Godot.Collections.Array subMeshData = [];
            subMeshData.Resize((int)Mesh.ArrayType.Max);
            var indicesSlice = indicesArray.Skip((int)subMesh.IndexBufferStart).Take((int)subMesh.IndexBufferLength);
            List<Vector3> subMeshPositions = new List<Vector3>();
            List<Vector3> subMeshNormals = new List<Vector3>();
            List<Color> subMeshColors = new List<Color>();
            foreach (int index in indicesSlice)
            {
                subMeshPositions.Add(positions[index]);
                subMeshNormals.Add(normals[index]);
                subMeshColors.Add(colors[index]);
            }
            subMeshData[(int)Mesh.ArrayType.Vertex] = subMeshPositions.ToArray();
            subMeshData[(int)Mesh.ArrayType.Normal] = subMeshNormals.ToArray();
            subMeshData[(int)Mesh.ArrayType.Color] = subMeshColors.ToArray();
            int surfaceIdx = arrayMesh.GetSurfaceCount();
            arrayMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, subMeshData);
            var shader = (Shader)GD.Load("res://editor.tres");
            var material = new ShaderMaterial();
            material.Shader = shader;
            arrayMesh.SurfaceSetMaterial(surfaceIdx, material);
            arrayMesh.SurfaceSetName(surfaceIdx, subMesh.Name);
        }
        Mesh = arrayMesh;
        reader.Close();
    }
}
*/