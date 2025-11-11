using Godot;
using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
	public class StormworksPropertyExtension(IStormworksLike target) : IPropertyMenuExtension
	{
		private readonly IStormworksLike Target = target;
		public void GetPropertyExtension(TreeItem extensionRoot)
		{
			extensionRoot.SetText(0, "Stormworks Object");
		}
		public void HandleItemEdited(TreeItem editedItem) 
		{
		
		}
		public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex) { }
	}
}
