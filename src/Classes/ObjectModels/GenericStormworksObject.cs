using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Resources;
using Mallet.src.Converters;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class GenericStormworksObject : MeshInstance3D
	{

		public StaticBody3D ColliderBody { get; set; }
		public CollisionShape3D BuildCollider()
		{
			if (ColliderBody != null) ColliderBody.QueueFree();
			StaticBody3D staticBody = new();
			CollisionShape3D collider = new();
			collider.Shape = Mesh.CreateConvexShape();
			staticBody.AddChild(collider);
			AddChild(staticBody);
			ColliderBody = staticBody;
			return collider;
		}

		public static BoxMesh CreateObjectRepresentitive(Vector3 size, string material)
		{
			var mesh = new BoxMesh()
			{
				Size = size,
				Material = GodotResourceServer.Get<Material>(material)
			};
			return mesh;
		}
		public static PlaneMesh CreatePlaneRepresenttive(Vector2 size, string material)
		{
			var mesh = new PlaneMesh()
			{
				Size = size,
				Material = GodotResourceServer.Get<Material>(material)
			};
			return mesh;
		}
		public static SphereMesh CreateLogicRepresentitive(float radius, string material)
		{
			var mesh = new SphereMesh()
			{
				Radius = radius,
				Height = radius * 2,
				Material = GodotResourceServer.Get<Material>(material)
			};
			return mesh;
		}
		public void PositionObject(XElement transform)
		{
			Transform = StormworksTransformConverter.FromTransformElement(transform);
		}
	}
}
