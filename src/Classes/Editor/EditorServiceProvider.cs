using Godot;
using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.Editor
{
	//Utility class for providing services that exist across the asset editor and the main editor.
	[GlobalClass]
	public partial class EditorServiceProvider : Node
	{
		public StormworksLoadable GetActiveLoadable()
		{
			throw new NotImplementedException();
		}
		public ActionManager GetActionManager()
		{
			throw new NotImplementedException();
		}
	}
}
