using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class DummyPropertyExtension : IPropertyMenuExtension
	{
		public void GetPropertyExtension(TreeItem extensionRoot) {}
		public void HandleItemEdited(object extensionItemObject, EventArgs _) {}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
