using Mallet.src.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Classes.PropertyMenu
{
	public class PropertyExtensionGroup : List<IPropertyMenuExtension>
	{
		public PropertyExtensionGroup(params IPropertyMenuExtension[] extensions) : base(extensions) { }
	}
}
