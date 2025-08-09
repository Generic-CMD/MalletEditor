using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Godot;

namespace Mallet.src.Converters
{
    //This exists because the stormworks tiles have a wildly invalid schema when it comes to xml properties beginning with numbers.
    //example: replaces <transform 00=> with <transform m00=> (m represents "matrix", because why not)
    //works with Xdocument because it easier to use than XMLdoc..
    public class IntermediateTileXMLConverter
    {
        public static XDocument fromStormworksRepresentation(String filepath)
        {
            //todo: this is naive and will explode if the user includes anything of this naming convention in their files.
            //good enough for e3.

            string rawXml = File.ReadAllText(filepath);

            rawXml = rawXml.Replace("30=", "m30=").Replace("31=", "m31=").Replace("32=", "m32=");
            rawXml = rawXml.Replace("00=", "m00=");
            rawXml = rawXml.Replace("01=", "m01=");
            rawXml = rawXml.Replace("02=", "m02=");
            rawXml = rawXml.Replace("10=", "m10=");
            rawXml = rawXml.Replace("11=", "m11=");
            rawXml = rawXml.Replace("12=", "m12=");
            rawXml = rawXml.Replace("20=", "m20=");
            rawXml = rawXml.Replace("21=", "m21=");
            rawXml = rawXml.Replace("22=", "m22=");

            XDocument Xdoc = XDocument.Parse(rawXml);

            return Xdoc;


            //var matrixAttributeMatches = Regex.Matches(rawTileString, @"\d\d=");
            //string convertedTileString = rawTileString;
            //foreach (Match matrixAttributeMatch in matrixAttributeMatches)
            //{
            //    convertedTileString = convertedTileString.Insert(matrixAttributeMatch.Index, "matrix");
            //}
            //var doc = new XmlDocument();
            //doc.LoadXml(convertedTileString);

        }
        public static string toStormworksRepresentation(XDocument InputDocument)
        {
            //todo: this is naive and will explode if the user includes anything of this naming convention in their files.
            //good enough for e3.

            string rawXml = InputDocument.ToString();
            rawXml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + rawXml;
            rawXml = rawXml.Replace("m30=", "30=").Replace("m31=", "31=").Replace("m32=", "32=");
            rawXml = rawXml.Replace("m00=", "00=");
            rawXml = rawXml.Replace("m01=", "01=");
            rawXml = rawXml.Replace("m02=", "02=");
            rawXml = rawXml.Replace("m10=", "10=");
            rawXml = rawXml.Replace("m11=", "11=");
            rawXml = rawXml.Replace("m12=", "12=");
            rawXml = rawXml.Replace("m20=", "20=");
            rawXml = rawXml.Replace("m21=", "21=");
            rawXml = rawXml.Replace("m22=", "22=");
            rawXml = rawXml.Replace("transform 00 = \"1\" 11 = \"1\" 22 = \"1\"", "transform");

            return rawXml;
        }
    }
}
