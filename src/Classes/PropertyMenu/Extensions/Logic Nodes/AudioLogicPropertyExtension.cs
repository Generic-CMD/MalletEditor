using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class AudioLogicPropertyExtension : IPropertyMenuExtension
	{
		private readonly StormworksAudioLogic AttachedElement;

		public AudioLogicPropertyExtension(StormworksAudioLogic attachedElement)
		{
			AttachedElement = attachedElement;
		}

		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Audio Logic");
			

			TreeItem properties = extensionRoot.CreateChild();
			properties.SetText(0, "Properties");

			TreeItem startFilename = properties.CreateChild();
			startFilename.SetText(0, "Start Filename");
			startFilename.SetText(1, AttachedElement.StartFilename ?? "");
			startFilename.SetEditable(1, true);

			TreeItem loopFilename = properties.CreateChild();
			loopFilename.SetText(0, "Loop Filename");
			loopFilename.SetText(1, AttachedElement.LoopFilename ?? "");
			loopFilename.SetEditable(1, true);

			TreeItem endFilename = properties.CreateChild();
			endFilename.SetText(0, "End Filename");
			endFilename.SetText(1, AttachedElement.EndFilename ?? "");
			endFilename.SetEditable(1, true);

			TreeItem rangeInner = properties.CreateChild();
			rangeInner.SetText(0, "Range Inner");
			rangeInner.SetText(1, AttachedElement.RangeInner.ToString());
			rangeInner.SetEditable(1, true);

			TreeItem rangeOuter = properties.CreateChild();
			rangeOuter.SetText(0, "Range Outer");
			rangeOuter.SetText(1, AttachedElement.RangeOuter.ToString());
			rangeOuter.SetEditable(1, true);

			TreeItem audioGain = properties.CreateChild();
			audioGain.SetText(0, "Audio Gain");
			audioGain.SetText(1, AttachedElement.AudioGain.ToString());
			audioGain.SetEditable(1, true);

			TreeItem underwaterAffected = properties.CreateChild();
			underwaterAffected.SetText(0, "Underwater Affected");
			underwaterAffected.SetCellMode(1, TreeItem.TreeCellMode.Check);
			underwaterAffected.SetChecked(1, AttachedElement.AudioUnderwaterAffected);
			underwaterAffected.SetEditable(1, true);

			TreeItem playDuration = properties.CreateChild();
			playDuration.SetText(0, "Play Duration");
			playDuration.SetText(1, AttachedElement.PlayDuration.ToString());
			playDuration.SetEditable(1, true);
		}
		

		private enum PropertyChildren
		{
			StartFilename,
			LoopFilename,
			EndFilename,
			RangeInner,
			RangeOuter,
			AudioGain,
			UnderwaterAffected,
			PlayDuration
		}

		public void HandleItemEdited(TreeItem editedItem)
		{
			var parentText = editedItem.GetParent().GetText(0);
			int index = editedItem.GetIndex();
			if (parentText == "Properties")
			{
				switch ((PropertyChildren)index)
				{
					case PropertyChildren.StartFilename:
						AttachedElement.StartFilename = editedItem.GetText(1);
						break;
					case PropertyChildren.LoopFilename:
						AttachedElement.LoopFilename = editedItem.GetText(1);
						break;
					case PropertyChildren.EndFilename:
						AttachedElement.EndFilename = editedItem.GetText(1);
						break;
					case PropertyChildren.RangeInner:
						AttachedElement.RangeInner = NumericInput.ReadFloat(editedItem, AttachedElement.RangeInner);
						break;
					case PropertyChildren.RangeOuter:
						AttachedElement.RangeOuter = NumericInput.ReadFloat(editedItem, AttachedElement.RangeOuter);
						break;
					case PropertyChildren.AudioGain:
						AttachedElement.AudioGain = NumericInput.ReadFloat(editedItem, AttachedElement.AudioGain);
						break;
					case PropertyChildren.UnderwaterAffected:
						AttachedElement.AudioUnderwaterAffected = editedItem.IsChecked(1);
						break;
					case PropertyChildren.PlayDuration:
						AttachedElement.PlayDuration = NumericInput.ReadInt(editedItem, AttachedElement.PlayDuration);
						break;
				}
			}
		}

		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
