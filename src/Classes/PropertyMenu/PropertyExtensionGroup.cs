using System.Collections.Generic;
using Mallet.src.Abstract;

namespace Mallet.src.Classes.PropertyMenu
{
	public class PropertyExtensionGroup : List<IPropertyMenuExtension>
	{
		public PropertyExtensionGroup(params IPropertyMenuExtension[] extensions) : base(extensions) { }
	}
}
