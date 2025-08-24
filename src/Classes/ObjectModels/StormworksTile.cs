using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Singletons;

namespace Mallet.src.Classes.ObjectModels
{
    /// <summary>
    /// Creates a new tile. This has special handling because its position is relative to the world.
    /// </summary>

    public partial class StormworksTile : Node3D
    {

        public string FileName { get; set; }

        public StormworksTile()
        {
            SetNotifyLocalTransform(true);
        }

        public void PositionTileByFile()
        {
            int TileLocationBaseIndex; // will help to parse positions when placing tile (assuming there is no manual override)
            //Edgecase handling since the devs naming conventions are difficult to parse consistantly, if at all:
            if (FileName.Contains("volcanic"))
            {
                TileLocationBaseIndex = 1;
            }
            else
            {
                TileLocationBaseIndex = 2;
            }

            string[] TilePositionInfo = FileName.Split("_");
            GD.Print("TilePositionInfo" + FileName);
            Vector2 RelativeTileOffset = new Vector2(float.Parse(TilePositionInfo?[TileLocationBaseIndex] ?? "0"), float.Parse(TilePositionInfo?[TileLocationBaseIndex + 1] ?? "0"));
            Position = new Vector3(RelativeTileOffset.X * 1000, 0, RelativeTileOffset.Y * 1000);
        }
        public void LoadTile()
        {
            FileInteractionCheck FileCheckNode = GetNode<FileInteractionCheck>("/root/Root/FileInteractionCheck");

            XDocument TileXML = IntermediateTileXMLConverter.FromStormworksRepresentation(ProjectSettings.GlobalizePath(FileCheckNode.CheckExistanceInMod($@"{GlobalVariables.SteamAppFilepath}/rom/data/tiles/{FileName}.xml")));

  
            Name = FileName;


            #region Load Tile Meshes
            var AllMeshElements = TileXML.Descendants("meshes").Elements("mesh");
            var PrematurePhysElements = TileXML.Descendants("physics_meshes").Elements("physics_mesh");
            var AllPhysElements = PrematurePhysElements.ToList();
            foreach (XElement MeshElement in AllMeshElements)
            {
                StormworksMesh NewMesh = new();
                AddChild(NewMesh);
                NewMesh.LoadFromXML(MeshElement);
                NewMesh.CreateCollider();
                if (!(GetTree().CurrentScene.SceneFilePath == "res://start.tscn"))
                {
                    foreach (XElement PhysElement in PrematurePhysElements)
                    {
                        string PhysID = Path.GetFileNameWithoutExtension(PhysElement.Attribute("file_name").Value);
                        string MeshPath = Path.GetFileNameWithoutExtension(NewMesh.FilePath);
                        if (PhysID == MeshPath || PhysID == MeshPath + "_phys" || CheckSyncedTransforms(MeshElement, PhysElement))
                        {
                            GD.Print($"Matched Phys Object {PhysID} with Mesh Element {NewMesh.Name}");
                            NewMesh.CreateAssociatedPhys(PhysElement, NewMesh.CreateNewPhys());
                            NewMesh.PhysFilePath = PhysElement.Attribute("file_name").Value;
                            
                            AllPhysElements.Remove(PhysElement);
                        }
                    }
                }
            }
            #endregion

            #region Load Tile Phys
            GD.Print("SCENE NAME "+ GetTree().CurrentScene.SceneFilePath);
            if (!(GetTree().CurrentScene.SceneFilePath == "res://start.tscn"))
            {
                GD.Print("SCENE NOT START");
                foreach (XElement PhysElement in AllPhysElements)
                {
                    StormworksPhys NewPhys = new();
                    AddChild(NewPhys);
                    NewPhys.LoadFromXML(PhysElement);
                }
            }
            #endregion

            #region Load Lights in Tile
            //Omni Lights
            var AllOmniElements = TileXML.Descendants("lights_omni").Elements("light");

            foreach (XElement OmniElement in AllOmniElements)
            {
                StormworksOmniLight NewOmniLight = new();
                AddChild(NewOmniLight);
                NewOmniLight.LoadFromXML(OmniElement);
            }
            //Spot Lights

            var AllSpotElements = TileXML.Descendants("lights_spot").Elements("light");

            foreach (XElement SpotElement in AllSpotElements)
            {
                StormworksSpotLight NewSpotLight = new();
                AddChild(NewSpotLight);
                NewSpotLight.LoadFromXML(SpotElement);

            }
            #endregion

            #region Load Tile Trees
            StormworksTree TileTrees = new StormworksTree();
            AddChild(TileTrees);
            TileTrees.AttributeName = FileName + "_instances" + ".xml";
            TileTrees.MeshPath = $"{GlobalVariables.SteamAppFilepath}/rom/meshes/trees/fir_tree.mesh";
            TileTrees.CreateEmptyArea();
            TileTrees.LoadAllFromXML();

            #endregion

            #region Load Interactables

            var AllInteractableElements = TileXML.Descendants("interactables").Elements("interactable");
 
            foreach (XElement InteractableElement in AllInteractableElements)
            {
                
                StormworksInteractable NewInteractable = new();
                AddChild(NewInteractable);
                NewInteractable.LoadFromXML(InteractableElement);

            }
            #endregion

            #region Load EditAreas

            var AllEditAreas = TileXML.Descendants("edit_areas").Elements("edit_area");

            foreach (XElement EditElement in AllEditAreas)
            {

                StormworksEditArea NewEdit = new();
                AddChild(NewEdit);
                NewEdit.LoadFromXML(EditElement);
   

            }
            #endregion

        }
        private bool CheckSyncedTransforms(XElement MeshInstance, XElement PhysInstance)
        {
            Transform3D MeshTransform = StormworksTransformConverter.FromTransformElement(MeshInstance.Element("transform"));
            //GD.Print($"Mesh Transform {MeshTransform}");
            Transform3D PhysTransform = StormworksTransformConverter.FromTransformElement(PhysInstance.Element("transform"));
            //GD.Print($"Phys Transform {PhysTransform}");
            if (MeshTransform == PhysTransform)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}




