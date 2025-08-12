using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Enum
{
    public enum ToolType
    {
        Move,
        Rotate,
        Scale,
        Pen,
        Tree,
        Array,
        None // this will be important to prevent selection while using tools
    }
}
