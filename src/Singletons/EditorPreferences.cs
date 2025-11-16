using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Singletons
{
    public class EditorPreferences
    {
        public static string StormworksSteamDirectory { get; set; }
        public static string StormworksAppDataDirectory { get; set; }

		public static event Action<object> PreferencesChanged;

		public static void NotifyPreferencesChanged(object sender)
		{
			PreferencesChanged.Invoke(sender);
		}
    }
}
