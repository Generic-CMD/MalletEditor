using Godot;
using Mallet.src.Classes.Dialogues;
using Mallet.src.Classes.Editor;
using System;
using System.Text.Json.Serialization;

public partial class SplitContainerSerializer : VSplitContainer
{
	[Export] HSplitContainer HorizontalSplit;
	public override void _Ready() 
	{
		CallDeferred(MethodName.LoadSavedOffset); // needs to be deferred, otherwise godot will override
		// HorizontalSplit.Dragged += (long offset) => MalletConfigJSONManager.SerializeJSON(explorerH: (int)offset);
		Dragged += (long offset) => MalletConfigJSONManager.SerializeJSON(explorerV: (int)offset);
	}
	private void LoadSavedOffset()
	{
		var json = MalletConfigJSONManager.DeserializeJSON();
		try
		{
			// HorizontalSplit.SplitOffset = (int)json.ProjectExplorerH; //TODO; split offset is depreciated but this works for now
			SplitOffset = (int)json.ProjectExplorerV;
		}
		catch (Exception ex)
		{
			ExceptionDialog.Instance("Could not find offset data in JSON! Try deleting config.json and restarting Mallet.", ex);
		}
	}
}
