using Godot;
using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
	//This class has a lot of gpt-esque comments because actions are weird and require thinking about timelines and stacks and stuff...
	[GlobalClass]
	public partial class ActionManager : Node
	{
		//The most recent addition represents the newest action (highest index)
		//The oldest addition represents the oldest action. (which will be deleted if the action history goes beyond the set length)

		//IF an action (or several) are undo'd, and then another action is created the above actions in the list are cleared until
		//the current point. Otherwise we have essentially broken the fabric of time.
		public List<IEditorAction> Actions { get; private set; }
		public int CurrentIndex { get; private set; } = 0;
		private int TopIndex { 
			get
			{
				return Actions.Count - 1;
			} 
		}
		public override void _Input(InputEvent @event)
		{
			if (@event.IsActionReleased("undo"))
			{
				Undo();
			}
			else if (@event.IsActionReleased("redo"))
			{
				Redo();
			}
		}
		private void ClearAction(IEditorAction actionToClear)
		{
			actionToClear.Clear();
			Actions.Remove(actionToClear);
		}
		public void Add(IEditorAction action)
		{
			Actions.Add(action);
			if (Actions.Count > 20) //TODO: make stored actions a config variable.
			{
				IEditorAction actionToClear = Actions.First();
				ClearAction(actionToClear);
			}
            //We need to clear the actions above the current index (since we are adding new data).
			//We dont need to worry about undoing them since the current index being below the top
			//Is indicative of this already occuring.
            if (CurrentIndex < TopIndex) 
			{
				//Clear up until (NOT INCLUDING) the current action.
				for (int i = TopIndex; i > CurrentIndex; i--)
				{
					IEditorAction actionToClear = Actions[i];
					ClearAction(actionToClear);
				}
			}
			CurrentIndex = TopIndex;
		}
		public void UndoTo(int index)
		{
			//Call restore up and including to the index.

		}
		public void Undo()
		{
			if (Actions.Count == 0)
			{
                throw new InvalidOperationException("Cannot undo if there is no action to undo.");
            }
			IEditorAction action = Actions.Last();
			action.Undo();
			if (CurrentIndex != 0)
			{
                CurrentIndex -= 1;
            }
		}
		public void RedoTo(int index)
		{

		}
		public void Redo()
		{
			if (CurrentIndex == TopIndex)
			{
				throw new InvalidOperationException("Cannot redo if there is no action to redo.");
			}
			IEditorAction action = Actions.Last();
			action.Redo();
			CurrentIndex += 1;
		}
	}
}
