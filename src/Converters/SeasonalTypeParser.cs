#nullable enable

using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallet.src.Converters
{
    public static class SeasonalTypeParser
    {
        public static SeasonalFlagType FromXMLValueString(string? value)
        {
            bool seasonalFlagParseSuccess = int.TryParse(value, out int seasonalFlag);
            //This should throw an error but just parse it baybeee
            //TODO: make this throw an error.
            if (seasonalFlag > (int)SeasonalFlagType.Halloween)
            {
                return SeasonalFlagType.None;
            }
            return seasonalFlagParseSuccess ? (SeasonalFlagType)seasonalFlag : SeasonalFlagType.None;
        }
    }
}