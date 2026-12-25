using System.IO;
using System.Xml.Linq;
using Godot;

namespace Mallet.src.Converters
{
	//This exists because the stormworks tiles have a wildly invalid schema when it comes to xml properties beginning with numbers.
	//example: replaces <transform 00=> with <transform m00=> (m represents "matrix", because why not)
	//works with Xdocument because it easier to use than XMLdoc..
	public class IntermediateTileXMLConverter
	{
		public static XDocument FromStormworksRepresentation(string filepath)
		{
			string rawXml = File.ReadAllText(filepath);
			//HACK: This should be a regex.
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

			XDocument Xdoc = XDocument.Parse(rawXml, LoadOptions.SetLineInfo);
			Xdoc.AddAnnotation(filepath.GetFile()); // adding this so that its easier to get the filename of the xdocument when error reporting
			return Xdoc;
		}
		public static string CreateTemplateModXML(string ProjectName)
		{
			//HACK: This should be a regex.
			string xmlFormat = $"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n<mod name=\"{ProjectName}\" author=\"None\" desc=\"Created by Mallet Editor\" />";
			return xmlFormat;
		}
		public static string ToStormworksRepresentation(XDocument InputDocument)
		{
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

			return rawXml;
		}
	}
}
