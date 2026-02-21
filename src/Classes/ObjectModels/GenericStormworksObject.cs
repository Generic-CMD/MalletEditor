using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Converters;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class GenericStormworksObject : MeshInstance3D
	{
		public CollisionShape3D BuildCollider()
		{
			StaticBody3D staticBody = new();
			CollisionShape3D collider = new();
			collider.Shape = Mesh.CreateTrimeshShape();
			staticBody.AddChild(collider);
			AddChild(staticBody);
			return collider;
		}

		public static BoxMesh CreateObjectRepresentitive(Vector3 size, string material)
		{
			var mesh = new BoxMesh()
			{
				Size = size,
				Material = GD.Load<Material>(material)
			};
			return mesh;
		}
		public static PlaneMesh CreatePlaneRepresenttive(Vector2 size, string material)
		{
			var mesh = new PlaneMesh()
			{
				Size = size,
				Material = GD.Load<Material>(material)
			};
			return mesh;
		}
		public static SphereMesh CreateLogicRepresentitive(float radius, string material)
		{
			var mesh = new SphereMesh()
			{
				Radius = radius,
				Height = radius*2,
				Material = GD.Load<Material>(material),
			};
			return mesh;
		}
		public void PositionObject(XElement transform)
		{
			Transform = StormworksTransformConverter.FromTransformElement(transform);
		}
	}
}
