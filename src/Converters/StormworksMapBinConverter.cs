using Godot;
using Mallet.src.Classes.Map;
using Mallet.src.Enum;
using Mallet.src.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallet.src.Exceptions;
using System.Xml;

namespace Mallet.src.Converters
{
    public static class StormworksMapBinConverter
    {
        private static readonly string BinMarker = "bin"; 
        private static readonly int VertexLayerAmount = 11;
        private static readonly int TextureLayerAmount = 10;
        private static readonly string[] VertexLayerColors = [
            "#d0d0c5", // Light gray
            "#a4b874", // Grass
            "#e3d08c", //Sand
            "#51b7d2", //Blue
            "#ffffff", //pure white
            "#8b6d5b", //red rock
            "#583e2c", //brown (dirt)
            "#51b7d2", //blue (again)
            "#47a3b8", //blue 1st darker shade
            "#3d8d9f", //blue 2nd darker shade
            "#327985" //blue 3rd darker shade
        ];
        private readonly static VertexLayerType[] RenderOrder = [
            VertexLayerType.SeaShade0,
            VertexLayerType.SeaShade1,
            VertexLayerType.SeaShade2,
            VertexLayerType.SeaShade3,
            VertexLayerType.Gray,
            VertexLayerType.Grass,
            VertexLayerType.Sand,
            VertexLayerType.Water,
            VertexLayerType.White,
            VertexLayerType.Rock,
            VertexLayerType.Dirt
        ];
        public static ImageTexture FromFile(string file)
        {
            FileStream fs = File.OpenRead(file);
            return FromFile(fs);
        }
        public static ImageTexture FromFile(FileStream filestream)
        {
            var vertexLayers = new List<VertexLayer>();
            var textureLayers = new List<TextureLayer>();
            using (BinaryReader reader = new BinaryReader(filestream))
            {
                int tVertex = 0;
                int tTexture = 0;
                for (int layerId = 0; layerId < VertexLayerAmount; layerId++)
                {
                    VertexLayerType vertexLayerType = (VertexLayerType)layerId;
                    GD.Print(vertexLayerType);
                    UInt16 vertexCount = reader.ReadUInt16();
                    tVertex = tVertex + vertexCount;
                    var vertices = new List<Vector2>();
                    for (int _ = 0; _ < vertexCount; _++)
                    {
                        //y is unused
                        float x = reader.ReadSingle();
                        reader.BaseStream.Seek(4, SeekOrigin.Current);
                        float y = reader.ReadSingle();
                        vertices.Add(new Vector2(x,y));
                    }
                    GD.Print(vertices.Count);
                    UInt16 indexCount = reader.ReadUInt16();
                    if ((float)indexCount / 3 % 1 != 0)
                    {
                        throw new CorruptFormatException(BinMarker,"index count is not divisible by 3. (bin)");
                    }
                    int triangleCount = indexCount / 3;
                    var triangles = new List<MapBinTriangle>();
                    for (int _ = 0; _ < triangleCount; _++)
                    {
                        UInt16 point1 = reader.ReadUInt16();
                        UInt16 point2 = reader.ReadUInt16();
                        UInt16 point3 = reader.ReadUInt16();
                        triangles.Add(new MapBinTriangle(point1, point2, point3));
                    }
                    GD.Print(triangles.Count);
                    vertexLayers.Add(new VertexLayer(vertices,vertexLayerType,triangles));
                }
                for (int layerId = 0;layerId < TextureLayerAmount; layerId++)
                {
                    TextureLayerType textureLayerType = (TextureLayerType)(layerId%2);

                    UInt16 vertexCount = reader.ReadUInt16();
                    var vertices = new List<Vector3UV>();
                    tTexture += vertexCount;
                    for (int _ = 0; _ < vertexCount; _++)
                    {
                        Vector3 vector = reader.ReadVector3();
                        float uvX = reader.ReadSingle();
                        float uvY = reader.ReadSingle();
                        Vector2 uv = new Vector2(uvX,uvY);
                        vertices.Add(new Vector3UV(vector, uv));
                    }
                    textureLayers.Add(new TextureLayer(textureLayerType,vertices));
                }
            }
            XmlDocument svgDocument = new XmlDocument();
            svgDocument.LoadXml(@"<svg xmlns=""http://www.w3.org/2000/svg"" xmlns:xlink=""http://www.w3.org/1999/xlink"" viewBox=""-500 -500 1000 1000"">

</svg>");
            XmlElement defsElement = svgDocument.CreateElement("defs");
            svgDocument.DocumentElement.AppendChild(defsElement);
            foreach (VertexLayerType vertexLayerType in RenderOrder)
            {
                VertexLayer vertexLayer = vertexLayers[(int)vertexLayerType];
                if (vertexLayer.Vertices.Count == 0)
                {
                    //Cannot filter out above because we need to do the indexcount read.
                    //This stops us from putting useless groups into the svg
                    continue;
                }
                string colorCode = VertexLayerColors[(int)vertexLayerType];
                XmlElement groupElement = svgDocument.CreateElement("g");
                groupElement.SetAttribute("fill", colorCode);
                groupElement.SetAttribute("stroke", colorCode);
                groupElement.SetAttribute("id", $"{vertexLayerType}");
                defsElement.AppendChild(groupElement);
                //todo: improve robustness, if vertexLayer doesnt exist for layerType let it be known.
                GD.Print(vertexLayer.VertexLayerType);
                foreach (MapBinTriangle triangle in vertexLayer.Triangles)
                {
                    var element = svgDocument.CreateElement("polygon");
                    element.SetAttribute("transform", "scale(1,-1)");
                    element.SetAttribute("points", $"{vertexLayer.Vertices[triangle.Point1].X},{vertexLayer.Vertices[triangle.Point1].Y} {vertexLayer.Vertices[triangle.Point2].X},{vertexLayer.Vertices[triangle.Point2].Y} {vertexLayer.Vertices[triangle.Point3].X},{vertexLayer.Vertices[triangle.Point3].Y}");
                    groupElement.AppendChild(element);
                }
                XmlElement useElement = svgDocument.CreateElement("use");
                useElement.SetAttribute("href", $"#{vertexLayerType}");
                svgDocument.DocumentElement.AppendChild(useElement);
            }
            Image image = new Image();
            image.LoadSvgFromString(svgDocument.OuterXml);
            return ImageTexture.CreateFromImage(image);
        }
    }
}
