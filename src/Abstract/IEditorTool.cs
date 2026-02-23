using Godot;

namespace Mallet.src.Abstract
{
	internal interface IEditorTool
	{

		public void SelectTool();
		public void DeselectTool();
		public void FetchToolWindow();
		public void CloseToolWindow();
		public void UseTool(); //TODO: better name
		public bool Active { get; set; }
		public PanelContainer ToolWindow { get; set; }
	}
}
