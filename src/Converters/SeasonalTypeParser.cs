#nullable enable

using Mallet.src.Enum;

namespace Mallet.src.Converters
{
    public static class SeasonalTypeParser
    {
        public static SeasonalFlagType FromXMLValueString(string? value)
        {
            bool seasonalFlagParseSuccess = int.TryParse(value, out int seasonalFlag);
			if (!seasonalFlagParseSuccess)
			{
				return SeasonalFlagType.None;
			}
            //This should throw an error but just parse it baybeee
            if (seasonalFlag < 0 | seasonalFlag > (int)SeasonalFlagType.Halloween)
            {
                return SeasonalFlagType.None;
            }
			return (SeasonalFlagType)seasonalFlag;
        }
    }
}