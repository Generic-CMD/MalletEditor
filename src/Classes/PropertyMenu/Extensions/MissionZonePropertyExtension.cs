using System;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class MissionZonePropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksMissionZone AttachedElement;
		private TreeItem SizeX, SizeY, SizeZ;

		public MissionZonePropertyExtension(StormworksMissionZone attachedElement)
		{
			AttachedElement = attachedElement;
		}

		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Mission Zone");

			TreeItem reverbGain = extensionRoot.CreateChild();
			reverbGain.SetText(0, "Audio Reverb Gain");
			reverbGain.SetText(1, AttachedElement.AudioReverbGain.ToString());
			reverbGain.SetEditable(1, true);

			TreeItem reverbAmount = extensionRoot.CreateChild();
			reverbAmount.SetText(0, "Audio Reverb Amount");
			reverbAmount.SetText(1, AttachedElement.AudioReverbAmount.ToString());
			reverbAmount.SetEditable(1, true);

			// Size
			TreeItem size = extensionRoot.CreateChild();
			size.SetText(0, "Size");

			SizeX = size.CreateChild();
			SizeX.SetText(0, "X");
			SizeX.SetText(1, AttachedElement.Scale.X.ToString());
			SizeX.SetEditable(1, true);

			SizeY = size.CreateChild();
			SizeY.SetText(0, "Y");
			SizeY.SetText(1, AttachedElement.Scale.Y.ToString());
			SizeY.SetEditable(1, true);

			SizeZ = size.CreateChild();
			SizeZ.SetText(0, "Z");
			SizeZ.SetText(1, AttachedElement.Scale.Z.ToString());
			SizeZ.SetEditable(1, true);

			AttachedElement.LocalTransformChanged += HandleScaleChange;

			// Outer Scale
			TreeItem outerScale = extensionRoot.CreateChild();
			outerScale.SetText(0, "Outer Scale");

			TreeItem outerScaleX = outerScale.CreateChild();
			outerScaleX.SetText(0, "X");
			outerScaleX.SetText(1, AttachedElement.OuterScale.X.ToString());
			outerScaleX.SetEditable(1, true);

			TreeItem outerScaleY = outerScale.CreateChild();
			outerScaleY.SetText(0, "Y");
			outerScaleY.SetText(1, AttachedElement.OuterScale.Y.ToString());
			outerScaleY.SetEditable(1, true);

			TreeItem outerScaleZ = outerScale.CreateChild();
			outerScaleZ.SetText(0, "Z");
			outerScaleZ.SetText(1, AttachedElement.OuterScale.Z.ToString());
			outerScaleZ.SetEditable(1, true);

			// Outer Offset
			TreeItem outerOffset = extensionRoot.CreateChild();
			outerOffset.SetText(0, "Outer Offset");

			TreeItem outerOffsetX = outerOffset.CreateChild();
			outerOffsetX.SetText(0, "X");
			outerOffsetX.SetText(1, AttachedElement.OuterOffset.X.ToString());
			outerOffsetX.SetEditable(1, true);

			TreeItem outerOffsetY = outerOffset.CreateChild();
			outerOffsetY.SetText(0, "Y");
			outerOffsetY.SetText(1, AttachedElement.OuterOffset.Y.ToString());
			outerOffsetY.SetEditable(1, true);

			TreeItem outerOffsetZ = outerOffset.CreateChild();
			outerOffsetZ.SetText(0, "Z");
			outerOffsetZ.SetText(1, AttachedElement.OuterOffset.Z.ToString());
			outerOffsetZ.SetEditable(1, true);
		}

		private enum ExtensionRootChildren
		{
			ID,
			ParentID,
			Properties,
			Size,
			OuterScale,
			OuterOffset
		}

		private enum PropertyChildren
		{
			AudioReverbGain,
			AudioReverbAmount
		}

		private enum Vec3Children { X, Y, Z }

		private void HandleScaleChange(object sender, EventArgs e)
		{
			SizeX.SetText(1, AttachedElement.Scale.X.ToString());
			SizeY.SetText(1, AttachedElement.Scale.Y.ToString());
			SizeZ.SetText(1, AttachedElement.Scale.Z.ToString());
		}

		public void Dispose()
		{
			AttachedElement.LocalTransformChanged -= HandleScaleChange;
		}

		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();

			if (parentText == "Mission Zone")
			{
				switch ((PropertyChildren)index)
				{
					case PropertyChildren.AudioReverbGain:
						AttachedElement.AudioReverbGain = NumericInput.ReadFloat(editedItem, AttachedElement.AudioReverbGain);
						break;
					case PropertyChildren.AudioReverbAmount:
						AttachedElement.AudioReverbAmount = NumericInput.ReadFloat(editedItem, AttachedElement.AudioReverbAmount);
						break;
				}
			}
			else if (parentText == "Size")
			{
				var s = AttachedElement.Scale;
				switch ((Vec3Children)index)
				{
					case Vec3Children.X: AttachedElement.Scale = new Vector3(NumericInput.ReadFloat(editedItem, s.X), s.Y, s.Z); break;
					case Vec3Children.Y: AttachedElement.Scale = new Vector3(s.X, NumericInput.ReadFloat(editedItem, s.Y), s.Z); break;
					case Vec3Children.Z: AttachedElement.Scale = new Vector3(s.X, s.Y, NumericInput.ReadFloat(editedItem, s.Z)); break;
				}
			}
			else if (parentText == "Outer Scale")
			{
				var os = AttachedElement.OuterScale;
				switch ((Vec3Children)index)
				{
					case Vec3Children.X: AttachedElement.OuterScale = new Vector3(NumericInput.ReadFloat(editedItem, os.X), os.Y, os.Z); break;
					case Vec3Children.Y: AttachedElement.OuterScale = new Vector3(os.X, NumericInput.ReadFloat(editedItem, os.Y), os.Z); break;
					case Vec3Children.Z: AttachedElement.OuterScale = new Vector3(os.X, os.Y, NumericInput.ReadFloat(editedItem, os.Z)); break;
				}
			}
			else if (parentText == "Outer Offset")
			{
				var oo = AttachedElement.OuterOffset;
				switch ((Vec3Children)index)
				{
					case Vec3Children.X: AttachedElement.OuterOffset = new Vector3(NumericInput.ReadFloat(editedItem, oo.X), oo.Y, oo.Z); break;
					case Vec3Children.Y: AttachedElement.OuterOffset = new Vector3(oo.X, NumericInput.ReadFloat(editedItem, oo.Y), oo.Z); break;
					case Vec3Children.Z: AttachedElement.OuterOffset = new Vector3(oo.X, oo.Y, NumericInput.ReadFloat(editedItem, oo.Z)); break;
				}
			}
		}

		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
