#nullable enable

using System;
using System.Xml.Linq;

namespace Mallet.src.Static
{
	public static class OptionalXAttribute
	{
		public static XAttribute? NullIfDefault(string name, object? value)
		{
			ArgumentNullException.ThrowIfNull(name);
			if (value is null)
			{
				return null;
			}
			return new XAttribute(name, value);
		}
	}
}
