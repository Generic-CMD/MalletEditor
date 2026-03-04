using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.Tile;
using Mallet.src.Singletons;

namespace Mallet.src.Classes.Editor
{
	public class ClipboardEntry
	{
		public ClipboardEntry(Type type, XElement data)
		{
			Type = type;
			Data = data;
		}
		public Type Type { get; set; }
		public XElement Data { get; set; }
	}

	[GlobalClass]
	public partial class CopyPasteManager : Node
	{
		[Export] private Node3D Cursor;
		[Export] private MalletEditorServiceProvider MalletEditorServiceProvider;
		public List<ClipboardEntry> Clipboard = new List<ClipboardEntry>();
		public override void _UnhandledInput(InputEvent @event)
		{
			if (Input.IsActionJustPressed("copy"))
			{
				if (EditorState.SelectedObjects.Count < 1)
				{
					NotificationDialog.Instance("No Object Selected!");
					return;
				}
				else if (EditorState.SelectedObjects.Count > 1) //TODO: will eventually support multi-object ctrlc v
				{
					NotificationDialog.Instance("More than one object selected, cannot copy!");
					return;
				}

				var selectedObject = EditorState.SelectedObjects[0] as ISelectable;
				if (selectedObject is IStormworksLike stormworksObject)
				{
					Clipboard.Add(new ClipboardEntry(stormworksObject.GetType(), stormworksObject.SerializeToXML()));
					CheckTruncateClipboard();
				}
				else
				{
					NotificationDialog.Instance("Object cannot be copied (not a member of IStormworksLike)!");
					return;
				}
			}
			if (Input.IsActionJustPressed("paste"))
			{
				if (Clipboard.Count < 1)
				{
					NotificationDialog.Instance("Clipboard is empty!");
					return;
				}
				var cEntry = Clipboard[Clipboard.Count - 1];
				//TODO: Exception handling for runtime reflection
				var method = typeof(StormworksTileBase)
					.GetMethod("InstansiateObjectFromXML")
					.MakeGenericMethod(cEntry.Type);

				var obj = (Node3D)method.Invoke(MalletEditorServiceProvider.GetActiveTile(), new object[] { cEntry.Data });
				obj.GlobalPosition = Cursor.GlobalPosition;
				var selectableObj = obj as ISelectable;
				selectableObj.BuildCollider();
			}
		}

		public void CheckTruncateClipboard()
		{
			var count = Clipboard.Count;
			if (count > 10)
			{
				Clipboard.RemoveAt(0);
			}
		}
		[Export] StormworksScene StormworksScene;
	}
}
