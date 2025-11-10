using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Enum;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksFire : MeshInstance3D, IStormworksLike<StormworksFire>, ISelectable
	{

		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "fires";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = true;
		public StormworksLoadable LoadableContainer { get; set; }
		#endregion

		#region ISelectable Properties Implementation
		public bool IsSelectable { get; set; } = true;

		public event EventHandler LocalTransformChanged;
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		#endregion

		//Stormworks Fire properties
		public float Magnitude { get; set; }
		public float Size { get; set; }
		public CollisionShape3D BuildCollider()
		{
			StaticBody3D staticBody = new();
			CollisionShape3D collider = new();
			collider.Shape = Mesh.CreateTrimeshShape();
			staticBody.AddChild(collider);
			AddChild(staticBody);
			return collider;
		}
		public XElement SerializeToXML()
		{
			var fireElement = new XElement("fire");
			fireElement.Add(
				new XAttribute("id", Id),
				ParentId != null ? new XAttribute("parent_id", ParentId) : null,
				Magnitude != 0 ? new XAttribute("magnitude", Magnitude) : null,
				Size != 0 ? new XAttribute("Size", Size) : null
			);
			return fireElement;
		}

		public static StormworksFire LoadFromXML(XElement xml)
		{
			var newFire = new StormworksFire()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml?.Attribute("parent_id").Value ?? null,
				Magnitude = (float?)xml.Attribute("magnitude") ?? 0f,
				Size = (float?)xml.Attribute("size") ?? 0f,
			};
			newFire.Mesh = ProjectResourceResolver.CreateObjectRepresentitive(new Vector3(newFire.Size, newFire.Magnitude, 1), "res://src/EditorMaterials/FireMaterial.tres");
			return newFire;

		}
		public IPropertyMenuExtension GetMenuExtension()
		{
			return new FirePropertyExtension(this);
		}
	}
}
