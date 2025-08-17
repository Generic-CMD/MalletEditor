using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;

namespace Mallet.src.Abstract
{
    internal interface IEditorTool
    {
        public void UpdateToolMenu(PanelContainer ToolConfig);
        public void ReadFromToolMenu();
        public void RunToolFunction();
        public void CloseToolMenu(PanelContainer ToolConfig);
    }
}
