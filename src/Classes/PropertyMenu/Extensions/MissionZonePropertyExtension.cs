using System;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
    public class MissionZonePropertyExtension : IPropertyMenuExtension
	{
        private readonly StormworksMissionZone AttachedElement;

        public MissionZonePropertyExtension(StormworksMissionZone attachedElement)
        {
            AttachedElement = attachedElement;
        }

        public void GetPropertyExtension(TreeItem extensionRoot)
        {
            extensionRoot.SetText(0, "Mission Zone");

            TreeItem identifier = extensionRoot.CreateChild();
            identifier.SetText(0, "ID");
            identifier.SetText(1, AttachedElement.Id);
            identifier.SetEditable(1, true);

            TreeItem parent = extensionRoot.CreateChild();
            parent.SetText(0, "Parent ID");
            parent.SetText(1, AttachedElement.ParentId);
            parent.SetEditable(1, true);

            TreeItem properties = extensionRoot.CreateChild();
            properties.SetText(0, "Properties");

            TreeItem reverbGain = properties.CreateChild();
            reverbGain.SetText(0, "Audio Reverb Gain");
            reverbGain.SetText(1, AttachedElement.AudioReverbGain.ToString());
            reverbGain.SetEditable(1, true);

            TreeItem reverbAmount = properties.CreateChild();
            reverbAmount.SetText(0, "Audio Reverb Amount");
            reverbAmount.SetText(1, AttachedElement.AudioReverbAmount.ToString());
            reverbAmount.SetEditable(1, true);

            // Size
            TreeItem size = extensionRoot.CreateChild();
            size.SetText(0, "Size");

            TreeItem sizeX = size.CreateChild();
            sizeX.SetText(0, "X");
            sizeX.SetText(1, AttachedElement.Size.X.ToString());
            sizeX.SetEditable(1, true);

            TreeItem sizeY = size.CreateChild();
            sizeY.SetText(0, "Y");
            sizeY.SetText(1, AttachedElement.Size.Y.ToString());
            sizeY.SetEditable(1, true);

            TreeItem sizeZ = size.CreateChild();
            sizeZ.SetText(0, "Z");
            sizeZ.SetText(1, AttachedElement.Size.Z.ToString());
            sizeZ.SetEditable(1, true);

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

        public void HandleItemEdited(TreeItem editedItem)
        {
            var parentText = editedItem.GetParent().GetText(0);
            int index = editedItem.GetIndex();

            if (parentText == "Mission Zone")
            {
                switch ((ExtensionRootChildren)index)
                {
                    case ExtensionRootChildren.ID:
                        AttachedElement.Name = editedItem.GetText(1);
                        editedItem.SetText(1, AttachedElement.Name);
                        break;
                    case ExtensionRootChildren.ParentID:
                        AttachedElement.ParentId = editedItem.GetText(1);
                        break;
                }
            }
            else if (parentText == "Properties")
            {
                switch ((PropertyChildren)index)
                {
                    case PropertyChildren.AudioReverbGain:
                        AttachedElement.AudioReverbGain = float.Parse(editedItem.GetText(1));
                        break;
                    case PropertyChildren.AudioReverbAmount:
                        AttachedElement.AudioReverbAmount = float.Parse(editedItem.GetText(1));
                        break;
                }
            }
            else if (parentText == "Size")
            {
                var s = AttachedElement.Size;
                switch ((Vec3Children)index)
                {
                    case Vec3Children.X: AttachedElement.Size = new Godot.Vector3(float.Parse(editedItem.GetText(1)), s.Y, s.Z); break;
                    case Vec3Children.Y: AttachedElement.Size = new Godot.Vector3(s.X, float.Parse(editedItem.GetText(1)), s.Z); break;
                    case Vec3Children.Z: AttachedElement.Size = new Godot.Vector3(s.X, s.Y, float.Parse(editedItem.GetText(1))); break;
                }
            }
            else if (parentText == "Outer Scale")
            {
                var os = AttachedElement.OuterScale;
                switch ((Vec3Children)index)
                {
                    case Vec3Children.X: AttachedElement.OuterScale = new Godot.Vector3(float.Parse(editedItem.GetText(1)), os.Y, os.Z); break;
                    case Vec3Children.Y: AttachedElement.OuterScale = new Godot.Vector3(os.X, float.Parse(editedItem.GetText(1)), os.Z); break;
                    case Vec3Children.Z: AttachedElement.OuterScale = new Godot.Vector3(os.X, os.Y, float.Parse(editedItem.GetText(1))); break;
                }
            }
            else if (parentText == "Outer Offset")
            {
                var oo = AttachedElement.OuterOffset;
                switch ((Vec3Children)index)
                {
                    case Vec3Children.X: AttachedElement.OuterOffset = new Godot.Vector3(float.Parse(editedItem.GetText(1)), oo.Y, oo.Z); break;
                    case Vec3Children.Y: AttachedElement.OuterOffset = new Godot.Vector3(oo.X, float.Parse(editedItem.GetText(1)), oo.Z); break;
                    case Vec3Children.Z: AttachedElement.OuterOffset = new Godot.Vector3(oo.X, oo.Y, float.Parse(editedItem.GetText(1))); break;
                }
            }
        }

        public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
    }
}
