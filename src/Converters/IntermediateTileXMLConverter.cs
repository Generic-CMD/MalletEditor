using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace Mallet.src.Converters
{
    //This exists because the stormworks tiles have a wildly invalid schema when it comes to xml properties beginning with numbers.
    //replaces <transform 00=> with <transform matrix00=>
    public class IntermediateTileXMLConverter
    {
        public static XmlDocument fromStormworksRepresentation(String rawTileString)
        {
            //todo: this is naive and will explode if the user includes anything of this naming convention in their files.
            //good enough for e3.
            var matrixAttributeMatches = Regex.Matches(rawTileString, @"\d\d=");
            string convertedTileString = rawTileString;
            foreach (Match matrixAttributeMatch in matrixAttributeMatches)
            {
                convertedTileString = convertedTileString.Insert(matrixAttributeMatch.Index, "matrix");
            }
            var doc = new XmlDocument();
            doc.LoadXml(convertedTileString);
            return doc;
        }
    }
}
