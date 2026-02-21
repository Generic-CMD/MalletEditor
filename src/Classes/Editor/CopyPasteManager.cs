using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Classes.Tile;
using Mallet.src.Singletons;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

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
		public List<ClipboardEntry> Clipboard = new List<ClipboardEntry>();
		public override void _UnhandledInput(InputEvent @event)
		{
			if (Input.IsActionJustPressed("copy"))
			{
				if (EditorState.SelectedObjects.Count < 1)
				{
					var window = new UserActionWindows.AcceptWindow("No Object Selected!");
					AddChild(window);
					return;
				}
				else if (EditorState.SelectedObjects.Count > 1) //TODO: will eventually support multi-object ctrlc v
				{
					var window = new UserActionWindows.AcceptWindow("More than one object selected, cannot copy!");
					AddChild(window);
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
					var window = new UserActionWindows.AcceptWindow("Object cannot be copied (not a member of IStormworksLike)!");
					AddChild(window);
					return;
				}
			}
			if (Input.IsActionJustPressed("paste"))
			{
				if (Clipboard.Count < 1)
				{
					var window = new UserActionWindows.AcceptWindow("Clipboard is empty!");
					AddChild(window);
					return;
				}
				var cEntry = Clipboard[Clipboard.Count - 1];
				//TODO: Exception handling for runtime reflection
				var method = typeof(StormworksTileBase)
					.GetMethod("InstansiateObjectFromXML")
					.MakeGenericMethod(cEntry.Type);

				var obj = (Node3D)method.Invoke(TestFind(), new object[] { cEntry.Data });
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
		public StormworksTile TestFind()
		{
			var Camera2DPosition = new Vector2(Cursor.GlobalPosition.X, Cursor.GlobalPosition.Z);
			foreach (StormworksTile Tile in StormworksScene.GetChildren())
			{
				var Tile2DPosition = new Vector2(Tile.GlobalPosition.X, Tile.GlobalPosition.Z);
				var XDifference = Math.Abs(Camera2DPosition.X - Tile2DPosition.X);
				var YDifference = Math.Abs(Camera2DPosition.Y - Tile2DPosition.Y);

				if (XDifference <= 500 && YDifference <= 500)
				{
					return Tile;
				}
				else
				{
					return null;
				}
			}
			return null;
		}
	}
}
