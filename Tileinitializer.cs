using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml.Linq;
using Godot;
using Mallet.src.Converters;
public partial class Tileinitializer : Node3D
{
    private TileCacheGlobal tileCache;
    private List<string> tilesSelected;
    private Vector2 TileCenterVector;
    private float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
    
    public override void _Ready()
    {
        TileCenterVector = new Vector2(0,0);
        tileCache = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
        tilesSelected = tileCache.tilesCache;


        foreach (string filename in tilesSelected)
        {
            string filepath = filename.Split("\n")[0];
            GD.Print(filepath);
            var fileBase = filepath.Split("_");
            var xPos = fileBase[2].ToInt();
            var yPos = fileBase[3].ToInt();
            LoadMeshesFromXml(filepath, new Vector2(xPos,yPos));
            var length = tilesSelected.Count();
            Position = new Vector3((-TileCenterVector.X), 0, -TileCenterVector.Y);
        }
    }

    private void LoadMeshesFromXml(string filepath, Vector2 offsets)
    {
        var filepathA = $"C:\\Program Files (x86)\\Steam\\steamapps\\common\\Stormworks\\rom\\data\\tiles\\{filepath}.xml";
        string rawXml = File.ReadAllText(filepathA);
        rawXml = rawXml.Replace("30=", "x=").Replace("31=","y=").Replace("32=","z=");

        XDocument doc = XDocument.Parse(rawXml);
        var meshes = doc.Descendants("meshes").Elements("mesh");
        var TileNode = new Node3D();
        TileNode.QueueFree();
        if (!HasNode(filepath)) 
        {
            TileNode = new Node3D();
            AddChild(TileNode);
            TileNode.Name = filepath;
            var tileX = offsets.X * 1000;
            var tileY = offsets.Y * 1000;
            TileNode.Position = new Vector3(tileX,0,tileY);
            minX = Math.Min(minX, tileX);
            maxX = Math.Max(maxX, tileX);
            minZ = Math.Min(minZ, tileY);
            maxZ = Math.Max(maxZ, tileY);
            TileCenterVector = new Vector2((minX+maxX)/2,(minZ + maxZ)/2);
            

        }


        foreach (var mesh in meshes)
        {

            string x,y,z;
            string id = mesh.Attribute("id").Value;
            string fileName = mesh.Attribute("file_name").Value;
            var transform = mesh.Element("transform");
            if (transform.HasAttributes)
            {
                x = transform.Attribute("x").Value;
                y = transform.Attribute("y").Value;
                z = transform.Attribute("z").Value;
            }
            else
            {
                x = "0";
                y = "0";
                z = "0";
            }
            var MeshNode = new StaticBody3D();
            TileNode.AddChild(MeshNode);

            MeshInstance3D MeshObject = new MeshInstance3D();
            MeshNode.AddChild(MeshObject);

            GD.Print(fileName);
            var meshFilePath = $"C:\\Program Files (x86)\\Steam\\steamapps\\common\\Stormworks\\rom\\{fileName}";

            MeshObject.Mesh = StormworksMeshConverter.fromFile(meshFilePath);
            var PhysShape = MeshObject.Mesh.CreateTrimeshShape();
            MeshObject.Name = "mesh_body";
            CollisionShape3D PhysObject = new CollisionShape3D();
            PhysObject.Shape = PhysShape;
            PhysObject.Name = "phys_body";
            MeshNode.AddChild(PhysObject);


            MeshNode.Name = id;
            MeshNode.Position = new Vector3(x.ToFloat(), y.ToFloat(), z.ToFloat());
            GD.Print($"Initialized mesh id {id} at {x},{y},{z}");
        }
    }
}

