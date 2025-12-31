using System;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Security.Policy;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Converters;
using Mallet.src.Enum;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksInteractable : 
		MeshInstance3D, 
		IStormworksLike,
		IStormworksLoadable<StormworksInteractable>,
		ISelectable
	{
		public string ParentId { get; set; }
		public string Id { get; set; }
		public string Label { get; set; }
		public InteractableType InteractType { get; set; }
        public StormworksLoadable LoadableContainer { get; set; }
		public bool IsInAsset { get; set; }
		public string AssetName { get; set; }
		public string TargetObjectId { get; set; }
		public string ElementType { get; } = "interactables";
		public bool DefaultTransformSerialization { get; } = true;
		public SeasonalFlagType SeasonalFlag { get; set; }
		public bool IsSelectable { get; set; } = true;
		public override void _Ready()
        {
            AddToGroup(ElementType);
			SetNotifyLocalTransform(true);
        }
        internal partial class InteractableRepresentative : BoxMesh
		{
			internal InteractableRepresentative(Vector3 DefinedSize)
			{
				Size = DefinedSize;
                Material = GD.Load<StandardMaterial3D>(@"res://src/EditorMaterials/InteractableMaterial.tres");
			}
		}

		//TODO: Implement Transform change event invocation
		public event EventHandler LocalTransformChanged;
		private void CreateInteractableRepresenative(Vector3 size)
		{
			Mesh = new InteractableRepresentative(size);
		}
		public CollisionShape3D BuildCollider()
		{
			StaticBody3D MeshStat = new();
			CollisionShape3D Collider = new();
			Collider.Shape = Mesh.CreateTrimeshShape();
			MeshStat.AddChild(Collider);
			AddChild(MeshStat);
			return Collider;
		}
		private Vector3 PlaceInteractable(XElement transform, XElement size)
		{
			Transform = StormworksTransformConverter.FromTransformElement(transform);
			return new Vector3(float.Parse(size.Attribute("x")?.Value ?? "0"), float.Parse(size.Attribute("y")?.Value ?? "0" ), float.Parse(size.Attribute("z")?.Value ?? "0"));
		}
		public static StormworksInteractable LoadFromXML(XElement element)
		{
			var InteractInt = int.Parse(element.Attribute("interact_type")?.Value ?? "0");
			var interactable = new StormworksInteractable()
			{
				Id = element.Attribute("id")?.Value ?? "interactable",
				TargetObjectId = element.Attribute("target_object_id")?.Value ?? null,
				Label = element.Attribute("label")?.Value ?? string.Empty,
				InteractType = (InteractableType)InteractInt
			};

			var transform = element.Element("transform");
			var size = element.Element("size");

			interactable.CreateInteractableRepresenative(interactable.PlaceInteractable(transform, size));
			return interactable;
		}
		public XElement SerializeToXML()
		{
			return new XElement("interactable",
				TargetObjectId != null ? new XAttribute("target_object_id", TargetObjectId) : null,
				Label != string.Empty ? new XAttribute("label", Label) : null,
				InteractType != InteractableType.Mechanical ? new XAttribute("interact_type", (int)InteractType) : null,
				new XElement("size",
					new XAttribute("x", Scale.X),
					new XAttribute("y", Scale.Y),
					new XAttribute("z", Scale.Z)
				)
			);
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new InteractablePropertyExtension(this)
			);
		}
	}
}
