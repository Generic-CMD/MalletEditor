using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class VolcanoMarkerPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksVolcanoMarker AttachedElement;

		public VolcanoMarkerPropertyExtension(StormworksVolcanoMarker attachedElement)
		{
			AttachedElement = attachedElement;
		}

		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Volcano Marker");

			TreeItem radius = extensionRoot.CreateChild();
			radius.SetText(0, "Radius");
			radius.SetText(1, AttachedElement.Radius.ToString());
			radius.SetEditable(1, true);

			TreeItem height = extensionRoot.CreateChild();
			height.SetText(0, "Height");
			height.SetText(1, AttachedElement.Height.ToString());
			height.SetEditable(1, true);

			TreeItem heightmapFilename = extensionRoot.CreateChild();
			heightmapFilename.SetText(0, "Heightmap Filename");
			heightmapFilename.SetText(1, AttachedElement.HeightmapFilename ?? "");
			heightmapFilename.SetEditable(1, true);

			TreeItem eruptionRadius = extensionRoot.CreateChild();
			eruptionRadius.SetText(0, "Eruption Radius");
			eruptionRadius.SetText(1, AttachedElement.EruptionRadius.ToString());
			eruptionRadius.SetEditable(1, true);

			TreeItem particleEffect = extensionRoot.CreateChild();
			particleEffect.SetText(0, "Particle Effect");
			particleEffect.SetText(1, AttachedElement.ParticleEffect ?? "");
			particleEffect.SetEditable(1, true);

			TreeItem particleRadius = extensionRoot.CreateChild();
			particleRadius.SetText(0, "Particle Radius");
			particleRadius.SetText(1, AttachedElement.ParticleRadius.ToString());
			particleRadius.SetEditable(1, true);

			// Heightmap Size
			TreeItem heightmapSize = extensionRoot.CreateChild();
			heightmapSize.SetText(0, "Heightmap Size");

			TreeItem hmSizeX = heightmapSize.CreateChild();
			hmSizeX.SetText(0, "X");
			hmSizeX.SetText(1, AttachedElement.HeightmapSize.X.ToString());
			hmSizeX.SetEditable(1, true);

			TreeItem hmSizeY = heightmapSize.CreateChild();
			hmSizeY.SetText(0, "Y");
			hmSizeY.SetText(1, AttachedElement.HeightmapSize.Y.ToString());
			hmSizeY.SetEditable(1, true);

			TreeItem hmSizeZ = heightmapSize.CreateChild();
			hmSizeZ.SetText(0, "Z");
			hmSizeZ.SetText(1, AttachedElement.HeightmapSize.Z.ToString());
			hmSizeZ.SetEditable(1, true);

			// Particle Offset
			TreeItem particleOffset = extensionRoot.CreateChild();
			particleOffset.SetText(0, "Particle Offset");

			TreeItem poX = particleOffset.CreateChild();
			poX.SetText(0, "X");
			poX.SetText(1, AttachedElement.ParticleOffset.X.ToString());
			poX.SetEditable(1, true);

			TreeItem poY = particleOffset.CreateChild();
			poY.SetText(0, "Y");
			poY.SetText(1, AttachedElement.ParticleOffset.Y.ToString());
			poY.SetEditable(1, true);

			TreeItem poZ = particleOffset.CreateChild();
			poZ.SetText(0, "Z");
			poZ.SetText(1, AttachedElement.ParticleOffset.Z.ToString());
			poZ.SetEditable(1, true);
		}

		private enum ExtensionRootChildren
		{
			Properties,
			HeightmapSize,
			ParticleOffset
		}

		private enum PropertyChildren
		{
			Radius,
			Height,
			HeightmapFilename,
			EruptionRadius,
			ParticleEffect,
			ParticleRadius
		}

		private enum Vec3Children { X, Y, Z }

		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();
			if (parentText == "Volcano Marker")
			{
				switch ((PropertyChildren)index)
				{
					case PropertyChildren.Radius:
						AttachedElement.Radius = NumericInput.ReadFloat(editedItem, AttachedElement.Radius);
						break;
					case PropertyChildren.Height:
						AttachedElement.Height = NumericInput.ReadFloat(editedItem, AttachedElement.Height);
						break;
					case PropertyChildren.HeightmapFilename:
						AttachedElement.HeightmapFilename = editedItem.GetText(1);
						break;
					case PropertyChildren.EruptionRadius:
						AttachedElement.EruptionRadius = NumericInput.ReadFloat(editedItem, AttachedElement.EruptionRadius);
						break;
					case PropertyChildren.ParticleEffect:
						AttachedElement.ParticleEffect = editedItem.GetText(1);
						break;
					case PropertyChildren.ParticleRadius:
						AttachedElement.ParticleRadius = NumericInput.ReadFloat(editedItem, AttachedElement.ParticleRadius);
						break;
				}
			}
			else if (parentText == "Heightmap Size")
			{
				var v = AttachedElement.HeightmapSize;
				switch ((Vec3Children)index)
				{
					case Vec3Children.X: AttachedElement.HeightmapSize = new Godot.Vector3(NumericInput.ReadFloat(editedItem, v.X), v.Y, v.Z); break;
					case Vec3Children.Y: AttachedElement.HeightmapSize = new Godot.Vector3(v.X, NumericInput.ReadFloat(editedItem, v.Y), v.Z); break;
					case Vec3Children.Z: AttachedElement.HeightmapSize = new Godot.Vector3(v.X, v.Y, NumericInput.ReadFloat(editedItem, v.Z)); break;
				}
			}
			else if (parentText == "Particle Offset")
			{
				var v = AttachedElement.ParticleOffset;
				switch ((Vec3Children)index)
				{
					case Vec3Children.X: AttachedElement.ParticleOffset = new Godot.Vector3(NumericInput.ReadFloat(editedItem, v.X), v.Y, v.Z); break;
					case Vec3Children.Y: AttachedElement.ParticleOffset = new Godot.Vector3(v.X, NumericInput.ReadFloat(editedItem, v.Y), v.Z); break;
					case Vec3Children.Z: AttachedElement.ParticleOffset = new Godot.Vector3(v.X, v.Y, NumericInput.ReadFloat(editedItem, v.Z)); break;
				}
			}
		}

		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
