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
        public void FetchToolMenu();
        public void ToolActive();
        public void CloseToolMenu();
    }
}
