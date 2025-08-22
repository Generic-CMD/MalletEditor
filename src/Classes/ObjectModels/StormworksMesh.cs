using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Converters;
using Mallet.src.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mallet.src.Classes.ObjectModels
{
    public partial class StormworksMesh : MeshInstance3D, IStormworksLike, ISelectable
    {
        private TileCacheGlobal globalData;

        public event EventHandler LocalTransformChanged;
        private Tree PropertyTree;
        public string FilePath { set; get; }
        public string PhysFilePath { set; get; }
        public string PhysElement { set; get; }
        public StormworksPhys ChildPhysicsObject { set; get; }
        public string ParentID { set; get; }
        public bool HasPhys { set; get; }
        public SeasonalFlagType SeasonalFlag { set; get; }
        public string ElementType { set; get; }
        public bool IsSelectable { get; set; } = true;
        public StormworksMesh()
        {
            SetNotifyLocalTransform(true);
            ElementType = "meshes";
        }

        public override void _Notification(int what)
        {
            if (what == NotificationLocalTransformChanged)
            {
                LocalTransformChanged?.Invoke(this,EventArgs.Empty);
            }
        }
        public XElement SerializeToXML()
        {
            return new XElement("mesh",
                new XAttribute("id",Name),
                ParentID != null? new XAttribute("parent_id",ParentID) : null,
                SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags",(int)SeasonalFlag) : null,
                new XAttribute("file_name", FilePath),
                StormworksTransformConverter.ToTransformElement(this)
            );
        }
        public void LoadMesh(string filePath)
        {
            FileInteractionCheck FileCheckNode = GetNode<FileInteractionCheck>("/root/Root/FileInteractionCheck");
            filePath = FileCheckNode.CheckExistanceInMod(filePath);
            ArgumentNullException.ThrowIfNull(filePath, nameof(filePath));
            Mesh = StormworksMeshConverter.FromFile(ProjectSettings.GlobalizePath(filePath));
        }
        /// <summary>
        /// Loads a StormworksMesh from the <Mesh> xml element.
        /// This involves a lot of IO, particularly with the mesh loading, so it should be called from a thread.
        /// LoadFromXML should only be called after the StormworksMesh has entered the scene tree.
        /// </summary>
        /// <param name="meshXML"></param>
        public void LoadFromXML(XElement meshXML)
        {
            globalData = GetNode<TileCacheGlobal>("/root/TileCacheGlobal");
            ArgumentNullException.ThrowIfNull(meshXML, nameof(meshXML));

            XAttribute meshIdAttribute = meshXML.Attribute("id");
            Name = meshIdAttribute.Value;

            XAttribute pathAttribute = meshXML.Attribute("file_name");
            FilePath = pathAttribute.Value;

            XAttribute parent_id = meshXML.Attribute("parent_id");
            ParentID = parent_id?.Value ?? null;


            XAttribute seasonalFlagAttribute = meshXML.Attribute("seasonal_flags");
            SeasonalFlag = SeasonalTypeParser.FromXMLValueString(seasonalFlagAttribute?.Value);
  
            LoadMesh($"{globalData.SteamAppFilepath}/rom/{FilePath}");

            XElement transformElement = meshXML.Element("transform");
            Transform = StormworksTransformConverter.FromTransformElement(transformElement);
            CreateCollider();
        }
        public void CreateAssociatedPhys(XElement MatchedElement, StormworksPhys PhysObject)
        {
            PhysObject.LoadFromXML(MatchedElement);
            PhysObject.IsChild = true;
            PhysObject.Transform = Transform3D.Identity;
        }
        public StormworksPhys CreateNewPhys()
        {
            StormworksPhys PhysObject = new StormworksPhys();
            AddChild(PhysObject);
            PhysObject.Visible = false;
            ChildPhysicsObject = PhysObject;
            HasPhys = true;
            return PhysObject;
        }
        public CollisionShape3D CreateCollider()
        {
            StaticBody3D StaticBody3D = new StaticBody3D();   
            CollisionShape3D MeshCollider = new CollisionShape3D();
            MeshCollider.Shape = Mesh.CreateTrimeshShape();
            AddChild(StaticBody3D);
            StaticBody3D.AddChild(MeshCollider);
            return MeshCollider;
        }
        public void GetPropertyTree(TreeItem specificRoot)
        {
            specificRoot.SetText(0,"Mesh");

            TreeItem MeshIdentifier = specificRoot.CreateChild(2);
            MeshIdentifier.SetText(0, "ID");
            MeshIdentifier.SetText(1, Name);
            MeshIdentifier.SetEditable(1, true);

            TreeItem MeshPather = specificRoot.CreateChild(3);
            MeshPather.SetText(0, "Mesh Filepath");
            MeshPather.SetText(1, FilePath);
            MeshPather.SetEditable(1, true);

            TreeItem PhysFilePather = specificRoot.CreateChild(4);
            PhysFilePather.SetText(0, "Phys Filepath");
            PhysFilePather.SetText(1, PhysFilePath);
            PhysFilePather.SetEditable(1, true);

            TreeItem PhysSettings = specificRoot.CreateChild(5);
            PhysSettings.SetText(0, "Has Phys");

            PhysSettings.SetCellMode(1, TreeItem.TreeCellMode.Check);
            PhysSettings.SetEditable(1, true);
            PhysSettings.SetChecked(1, HasPhys);

            TreeItem ParentIDSettings = specificRoot.CreateChild(6);
            ParentIDSettings.SetText(0, "Parent ID");
            ParentIDSettings.SetText(1, ParentID);
            ParentIDSettings.SetEditable(1, true);

            //PhysSettings.IsChecked(1);
            PropertyTree = specificRoot.GetTree();

        }
        public void HandleItemEdited(object editedItemObject, EventArgs _e)
        {
            
            TreeItem editedItem = editedItemObject as TreeItem;
            if (editedItem.GetIndex() == 0)
            {
                Name = editedItem.GetText(1);
            }
            else if (editedItem.GetIndex() == 1)
            {
                FilePath = editedItem.GetText(1);

                LoadMesh($"{globalData.SteamAppFilepath}/rom/{FilePath}");
            }
            else if (editedItem.GetIndex() == 2)
            {
                PhysFilePath = editedItem.GetText(1);
                if (ChildPhysicsObject != null)
                {
                    RemoveChild(ChildPhysicsObject);
                    ChildPhysicsObject.QueueFree();
                }

                ChildPhysicsObject = CreateNewPhys();
                ChildPhysicsObject.LoadPhys($"{globalData.SteamAppFilepath}/rom/{PhysFilePath}");

            }
            else if (editedItem.GetIndex() == 3)
            {
                bool isChecked = editedItem.IsChecked(1);
                HasPhys = isChecked;
                if (!HasPhys)
                {
                    if (ChildPhysicsObject != null)
                    {
                        RemoveChild(ChildPhysicsObject);
                        ChildPhysicsObject.QueueFree();
                    }
                }
                else
                {
                    ChildPhysicsObject = CreateNewPhys();
                    ChildPhysicsObject.LoadPhys($"{globalData.SteamAppFilepath}/rom/{PhysFilePath}");
                }
            }
            else if (editedItem.GetIndex() == 4)
            {
                ParentID = editedItem.GetText(1);
            }

        }
    }
}
    


    