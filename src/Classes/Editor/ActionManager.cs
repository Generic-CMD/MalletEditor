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
		public List<IEditorAction> Actions { get; private set; } = new List<IEditorAction>();
		//WARNING: this value cannot always be used to get the latest action, as it can be -1
		//in the edge case that we have undone the last action in the stack and are now referring to a 
		//"dummy" (not real) action. In this case just take Actions[0] as the action to interact with for redo operations.
		public int CurrentIndex { get; private set; } = 0;
		private int TopIndex { 
			get
			{
				if (Actions.Count == 0) return 0;
				return Actions.Count - 1;
			} 
		}
		public override void _Input(InputEvent @event)
		{
			if (@event.IsActionPressed("undo"))
			{
				Undo();
			}
			else if (@event.IsActionPressed("redo"))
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
			if (TopIndex > CurrentIndex) //We are adding a new action, so we need to fully clear the above actions.
            {
				GD.Print("clearing");
				//Clear up until (NOT INCLUDING) the current action.
				for (int i = TopIndex; i > CurrentIndex; i--)
				{
					IEditorAction actionToClear = Actions[i];
					ClearAction(actionToClear);
				}
			}
            Actions.Add(action);
            if (Actions.Count > 20) //TODO: make stored actions a config variable.
            {
                IEditorAction actionToClear = Actions.First();
                ClearAction(actionToClear);
            }
            CurrentIndex = TopIndex;
			GD.Print(CurrentIndex);
			GD.Print(Actions.Count);
		}
		public void UndoTo(int index)
		{

		}
		public void Undo()
		{
			if (Actions.Count == 0 || CurrentIndex == -1)
			{
				throw new InvalidOperationException("Cannot undo if there is no action to undo.");
			}
			IEditorAction action = Actions[CurrentIndex];
			GD.Print($"Undo Action: {action.Name}");
            action.Undo();
            CurrentIndex -= 1;
		}
		public void RedoTo(int index)
		{
			
		}
		public void Redo()
		{
			if (Actions.Count == 0 || CurrentIndex == TopIndex)
			{
				throw new InvalidOperationException("Cannot redo if there is no action to redo.");
            }
			//Current index is the "dummy" action pointer.
			GD.Print(CurrentIndex);
			if (CurrentIndex == -1)
			{
				CurrentIndex = 0;
            }
			else
			{
                CurrentIndex += 1;
            }
            IEditorAction action = Actions[CurrentIndex];
            action.Redo();
            GD.Print($"Redo Action: {CurrentIndex}");
        }
	}
}
