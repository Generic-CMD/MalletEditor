using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mallet.src.Extensions;
using Mallet.src.Exceptions;
using Mallet.src.Enum;
using Mallet.src.Exceptions.Converter;
using Mallet.src.Abstract;

namespace Mallet.src.Converters
{
	public static class StormworksMeshConverter
	{
		private readonly struct StormworksSubMesh(string name, UInt16 nameLengthBytes, ShaderType shader, UInt32 indexBufferStart, UInt32 indexBufferLength)
		{
			public readonly string Name { get; } = name;
			public readonly UInt16 NameLengthBytes { get; } = nameLengthBytes;
			public readonly ShaderType Shader { get; } = shader;
			public readonly UInt32 IndexBufferStart { get; } = indexBufferStart;
			public readonly UInt32 IndexBufferLength { get; } = indexBufferLength;
		}
		private static readonly string MeshMarker = "mesh";
		/// <summary>
		/// Returns a mesh given the path to a stormworks .mesh file.
		/// </summary>
		/// <exception cref="CorruptFormatException"></exception>
		/// <exception cref="IncorrectFormatException"></exception>
		/// <inheritdoc cref="File.OpenRead(string)" path="/exception"/>
		public static ArrayMesh FromFile(string filename)
		{
			ArgumentNullException.ThrowIfNullOrWhiteSpace(filename);
			var fs = File.OpenRead(filename);
			return FromFile(fs);
		}
		public static ArrayMesh FromFile(Stream fileStream)
		{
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
						throw new CorruptFormatException("Index count is invalid.");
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
						throw new CorruptFormatException("Index buffer length is invalid.");
					}

					//Header 2
					reader.BaseStream.Seek(2, SeekOrigin.Current);

					UInt16 shaderId = reader.ReadUInt16();
					ShaderType? shader = (ShaderType)shaderId;
					if (!shader.HasValue)
					{
						throw new CorruptFormatException("Invalid shader Id specified.");
					}

					//Misc headers
					reader.BaseStream.Seek(4 * 3 + 4 * 3 + 2, SeekOrigin.Current);

					UInt16 nameLengthBytes = reader.ReadUInt16();
					if (nameLengthBytes > 1000)
					{
						throw new CorruptFormatException("Surface name length is suspiciously long (> 1000 chars)");
					}

					char[] nameBytes = reader.ReadChars(nameLengthBytes);
					string name = new(nameBytes);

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
				Material material = (Material)GD.Load($"res://StormworksMaterials/{subMesh.Shader.ToString()}.tres");
				arrayMesh.SurfaceSetMaterial(surfaceId, material);
				arrayMesh.SurfaceSetName(surfaceId, subMesh.Name);
			}
			return arrayMesh;
		}
	}
}
