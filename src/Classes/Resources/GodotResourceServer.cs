using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Godot;

namespace Mallet.src.Classes.Resources
{
	public static class GodotResourceServer
	{
		private static readonly ConcurrentDictionary<string, Resource> cache = [];
		private record LoadRequest(string Path, TaskCompletionSource<Resource> Tcs);
		private record MaterialRequest(GeometryInstance3D Target, Material Mat);
		private static readonly ConcurrentQueue<LoadRequest> pendingLoads = new();
		private static readonly ConcurrentQueue<MaterialRequest> pendingMaterials = new();

		/// <summary>
		/// must be called from main thread each frame to process queued requests from background threads
		/// </summary>
		public static void ProcessMainThread()
		{
			while (pendingLoads.TryDequeue(out LoadRequest request))
			{
				try
				{
					if (!cache.TryGetValue(request.Path, out Resource resource))
					{
						resource = GD.Load(request.Path);
						cache[request.Path] = resource;
					}
					request.Tcs.SetResult(resource);
				}
				catch (Exception ex)
				{
					request.Tcs.SetException(ex);
				}
			}
			while (pendingMaterials.TryDequeue(out MaterialRequest request))
			{
				request.Target.MaterialOverride = request.Mat;
			}
		}

		/// <summary>
		/// returns a cached Godot resource at the given path
		/// </summary>
		/// <typeparam name="T">The expected resource type</typeparam>
		/// <param name="path">The res:// path to the resource.</param>
		/// <returns>The loaded resource <typeparamref name="T"/>.</returns>
		public static T Get<T>(string path) where T : Resource
		{
			if (cache.TryGetValue(path, out Resource cached))
				return (T)cached;

			if (OS.GetThreadCallerId() == OS.GetMainThreadId())
			{
				var resource = GD.Load<T>(path);
				cache[path] = resource;
				return resource;
			}

			var tcs = new TaskCompletionSource<Resource>();
			pendingLoads.Enqueue(new LoadRequest(path, tcs));
			return (T)tcs.Task.GetAwaiter().GetResult();
		}

		/// <summary>
		/// Sets MaterialOverride on a GeometryInstance3D safely from any thread
		/// </summary>
		/// <param name="target">The node to set the material on</param>
		/// <param name="material">The material to assign</param>
		public static void SetMaterialOverride(GeometryInstance3D target, Material material)
		{
			if (OS.GetThreadCallerId() == OS.GetMainThreadId())
			{
				target.MaterialOverride = material;
				return;
			}
			pendingMaterials.Enqueue(new MaterialRequest(target, material));
		}
	}
}