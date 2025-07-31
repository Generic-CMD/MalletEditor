using System;
using Godot;
using Mallet.src.Converters;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Windows.Forms.Design;

namespace Mallet.src.Abstract
{
    //Serves to build the internal state for the editor - this is pretty semi-poor code, apologies
    public class InternalStateInitializers
    {

        public static Transform3D ConvertXMLTransformElements(XElement ActiveMesh)
        {
            float x, y, z;
           
            var transform = ActiveMesh.Element("transform");

            #region IdentifyTransforms
            x = float.Parse(transform.Attribute("m30")?.Value ?? "0");
            y = float.Parse(transform.Attribute("m31")?.Value ?? "0");
            z = float.Parse(transform.Attribute("m32")?.Value ?? "0");

            
            float m00 = float.Parse(transform.Attribute("m00")?.Value ?? "0");
            float m01 = float.Parse(transform.Attribute("m01")?.Value ?? "0");
            float m02 = float.Parse(transform.Attribute("m02")?.Value ?? "0");
            float m10 = float.Parse(transform.Attribute("m10")?.Value ?? "0");
            float m11 = float.Parse(transform.Attribute("m11")?.Value ?? "0");
            float m12 = float.Parse(transform.Attribute("m12")?.Value ?? "0");
            float m20 = float.Parse(transform.Attribute("m20")?.Value ?? "0");
            float m21 = float.Parse(transform.Attribute("m21")?.Value ?? "0");
            float m22 = float.Parse(transform.Attribute("m22")?.Value ?? "0");
            #endregion

            Vector3 xAxis = new Vector3(m00, m01, m02);
            Vector3 yAxis = new Vector3(m10, m11, m12);
            Vector3 zAxis = new Vector3(m20, m21, m22);

            #region VectorInsurance
            if (xAxis == Vector3.Zero)
            {
                xAxis = Vector3.Right;
            }
            if (yAxis == Vector3.Zero)
            {
                yAxis = Vector3.Up;
            }
            if (zAxis == Vector3.Zero)
            {
                zAxis = Vector3.Back;
            }
            #endregion

            Basis FormedBasis = new Basis(xAxis, yAxis, zAxis);

            if (FormedBasis.Determinant() == 0)
            {
                FormedBasis = Basis.Identity;
            }

            return new Transform3D(FormedBasis, new Vector3 (x,y,z));
        }

        static float minX = float.MaxValue, maxX = float.MinValue;
        static float minZ = float.MaxValue, maxZ = float.MinValue;

        public static Vector2 RenderTileEditorState(Node3D root, MeshInstance3D OceanPlaneNode, string FileName)
        {
            var PureFileNameArray = FileName.Replace("\n", "").Split("_");


            PlaneMesh OceanPlaneMeshObject = new PlaneMesh();

            Vector2 TileOffsets = new Vector2(PureFileNameArray[2].ToInt() * 1000, PureFileNameArray[3].ToInt() * 1000);

            minX = Math.Min(minX, TileOffsets.X);
            maxX = Math.Max(maxX, TileOffsets.X);
            minZ = Math.Min(minZ, TileOffsets.Y);
            maxZ = Math.Max(maxZ, TileOffsets.Y);

            Vector2 CenterOfTileGroup = new Vector2(-(minX + maxX) / 2, -(minZ + maxZ) / 2);
            root.Position = new Vector3(CenterOfTileGroup.X, 0, CenterOfTileGroup.Y);   
            OceanPlaneNode.Position = new Vector3(-CenterOfTileGroup.X, 0, -CenterOfTileGroup.Y);
            OceanPlaneMeshObject.Size = new Vector2((maxX - minX) + 1000, (maxZ - minZ) + 1000);
            OceanPlaneNode.Mesh = OceanPlaneMeshObject;
            

            return TileOffsets;
        }
        //public static Vector2 DeriveOffsetFromFilename(string FileName)
        //{
        //    var PureFileNameArray = FileName.Replace("\n", "").Split("_")
        //    return new Vector2(PureFileNameArray[2].ToInt(), PureFileNameArray[3].ToInt());
        //}
        public static void InitializeTileandMeshes(Node parent, string FileNameOfTile, string SteamAppDirectory)
        {
            FileNameOfTile = FileNameOfTile.Replace("\n", "");
            MeshInstance3D OceanPlaneInstance = parent.GetNode<MeshInstance3D>("ocean");

            string CompletePathToTileXML = @$"{SteamAppDirectory}\rom\data\tiles\{FileNameOfTile}.xml";
            GD.Print("Registered Path: " + CompletePathToTileXML);

            XDocument Xdoc = IntermediateTileXMLConverter.fromStormworksRepresentation(CompletePathToTileXML);

            var meshes = Xdoc.Descendants("meshes").Elements("mesh"); // I probably dont have to first check into just "meshes" but its a good safety-mysterious tile xmls out there..

            Node3D TileNode;

            if (!parent.HasNode(FileNameOfTile))
            {
                TileNode = new Node3D();
                parent.AddChild(TileNode);
                TileNode.Name = FileNameOfTile;
                Vector2 TileOffsets = RenderTileEditorState((Node3D)parent,OceanPlaneInstance, FileNameOfTile);

                TileNode.Position = new Vector3(TileOffsets.X, 0, TileOffsets.Y);
            }
            else
            {
                TileNode = parent.GetNode<Node3D>(FileNameOfTile);
            }

            foreach (var mesh in meshes)
            {

                Meshhandler MeshNode = new Meshhandler();

                string fileName = mesh.Attribute("file_name").Value;
                string id = mesh.Attribute("id").Value;

                TileNode.AddChild(MeshNode);

                MeshInstance3D MeshObject = new MeshInstance3D();
                MeshNode.AddChild(MeshObject);

                GD.Print(fileName);
                var meshFilePath = $"{SteamAppDirectory}\\rom\\{fileName}";

                MeshObject.Mesh = StormworksMeshConverter.FromFile(meshFilePath);
                var PhysShape = MeshObject.Mesh.CreateTrimeshShape();
                MeshObject.Name = "mesh_body";

                CollisionShape3D PhysObject = new CollisionShape3D();
                PhysObject.Shape = PhysShape;
                PhysObject.Name = "phys_body";
                MeshNode.AddChild(PhysObject);

                MeshNode.Transform = ConvertXMLTransformElements(mesh);

                Script script_resource = GD.Load<Script>("res://Meshhandler.cs");
                MeshNode.SetScript(script_resource);
                MeshNode.init();

                MeshNode.Name = "meshobj:" + id;

            }
        }

        public static void InitializeLights(Node parent, string FileNameOfTile, string SteamAppDirectory)
        {
            FileNameOfTile = FileNameOfTile.Replace("\n", "");
            var TileNode = parent.GetNode<Node3D>(FileNameOfTile);
            string CompletePathToTileXML = @$"{SteamAppDirectory}\rom\data\tiles\{FileNameOfTile}.xml";
            XDocument Xdoc = IntermediateTileXMLConverter.fromStormworksRepresentation(CompletePathToTileXML);
            var OmniLights = Xdoc.Descendants("lights_omni").Elements("light");
            var SpotLights = Xdoc.Descendants("light_spot").Elements("light");
            var TubeLights = Xdoc.Descendants("lights_tube").Elements("light");

            foreach (var light in OmniLights)
            {
                Color LightColor;
                StaticBody3D LightParent = new StaticBody3D()
                {
                    Name = "olight_"+(string)light.Attribute("id") 
                };
                CollisionShape3D LightCollider = new CollisionShape3D();
                float LightRange = (float)light.Attribute("radius");
                var LightColorElement = light?.Element("color");
 
                LightColor = new Color(
                    Mathf.Clamp(float.Parse(LightColorElement.Attribute("x")?.Value ?? "0"),0f,1f),
                    Mathf.Clamp(float.Parse(LightColorElement.Attribute("y")?.Value ?? "0"), 0f, 1f),
                    Mathf.Clamp(float.Parse(LightColorElement.Attribute("z")?.Value ?? "0"), 0f, 1f)
                );
                var newMaterial = (ShaderMaterial)GD.Load<Material>("res://StormworksMaterials//Wireframe.tres").Duplicate();
                newMaterial.SetShaderParameter("albedo",new Color(LightColor,1));

                MeshInstance3D LightSurrogate = new MeshInstance3D()
                {
                    Name = "lightmesh",
                    Mesh = new SphereMesh()
                    {
                        Radius = 0.4f,
                        Height = 0.8f

                    },
                    MaterialOverride = newMaterial


                };
                
                
                LightCollider.Shape = new SphereShape3D()
                {
                    Radius = 0.4f
                };
                OmniLight3D LightObject = new OmniLight3D();
                LightObject.OmniRange = LightRange*40;
                LightObject.LightEnergy = 10;
               
                XElement LightTransformObject = light.Element("Transform");
                LightParent.AddChild(LightCollider);
                LightParent.AddChild(LightSurrogate);
                LightParent.AddChild(LightObject);
                LightObject.LightColor = LightColor;
                LightParent.Transform = ConvertXMLTransformElements(light);
                string ParentName = LightParent.Name;

                TileNode.AddChild(LightParent);
                
                Script script_resource = GD.Load<Script>("res://Meshhandler.cs");
                LightParent.SetScript(script_resource);
                Meshhandler LightParentScript = TileNode.GetNode<Meshhandler>(ParentName);
                
                
                LightParentScript.init();
            }
        }

        public static void InitializeInteractables()
        {

        }

        public static void InitializeLogicNodes()
        {

        }

        public static void InitializeEditAreas()
        {

        }

        public static void InitializeMisc()
        {

        }

    }
}



