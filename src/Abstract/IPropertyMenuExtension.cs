using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Abstract
{
    public interface IPropertyMenuExtension
    {
        public void GetPropertyExtension(TreeItem extensionRoot);
        public void HandleItemEdited(object editedItemObject, EventArgs _e);
        public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex);
    }
}
