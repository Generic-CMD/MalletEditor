using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;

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
				Material = GD.Load<StandardMaterial3D>(material)
			};
			Mesh = mesh;
			return mesh;
		}
	}
}
