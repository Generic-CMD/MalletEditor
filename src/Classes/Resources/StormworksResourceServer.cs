 using Godot;
using System;
using System.Collections.Generic;
using Mallet.src.Converters;
using Mallet.src.Exceptions.Mesh;
using Mallet.src.Exceptions.Converter;

namespace Mallet.src.Classes.Resources
{
	/// <summary>
	/// Class that handles loading and caching for Stormworks Resources (Meshes)
	/// </summary>
	public static class StormworksResourceServer
	{
		private static readonly Dictionary<string, WeakRef> cache = [];

		private static ArrayMesh LoadFromFile(string path)
		{
			
			var ext = path.GetExtension();
			switch (ext)
			{
				case "mesh":
					return StormworksMeshConverter.FromFile(path);
				case "phys":
					return StormworksPhysConverter.FromFile(path);
				default:
					return null;
			}
		}
		/// <summary>
		/// Returns a mesh given a path
		/// </summary>
		/// <param name="path">
		/// Rom-relative path to 
		/// </param>
		/// <exception cref="ArgumentNullException"></exception>
		/// <exception cref="LoadMeshException"></exception>
		/// <inheritdoc cref="StormworksMeshConverter.FromFile(string)" path="/exception"></inheritdoc>/>
		public static ArrayMesh GetMesh(string path)
		{
			if (cache.TryGetValue(path,out var reference) && (ArrayMesh)reference.GetRef() is var mesh && mesh is not null)
			{
				return mesh;
			}
			else
			{
				ArrayMesh newMesh = LoadFromFile(path);
				if (newMesh is null)
				{
					throw new LoadMeshException("Attempted to load from a path that is not a .phys or .mesh");
				}
				cache.Add(path, GodotObject.WeakRef(newMesh));
				return newMesh;
			}
		}
		/// <summary>
		/// Culls empty references from the internal cache.
		/// </summary>
		/// <remarks>
		/// Should be called during an editor unload event when many references are likely to become invalid
		/// </remarks>
		public static void Cull()
		{
			foreach (var pair in cache)
			{
				if ((ArrayMesh)pair.Value.GetRef() is null)
				{
					cache.Remove(pair.Key);
				}
			}
		}

	}
}
