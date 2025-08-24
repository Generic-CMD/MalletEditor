using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Converters;
using Mallet.src.Enum;
using static Mallet.src.Classes.ObjectModels.StormworksInteractable;

namespace Mallet.src.Classes.ObjectModels
{
    internal partial class EditAreaRepresentative : BoxMesh
    {
        internal EditAreaRepresentative()
        {
            Size = new Vector3(1, 1, 1);
            Material = GD.Load<StandardMaterial3D>(@"res://EditorMaterials/EditMaterial.tres");
     
        }
    }

    public partial class StormworksEditArea : MeshInstance3D, IStormworksLike, ISelectable
    {
        public string ID { get; set; }
        public int GridSize { set; get; }
        public bool IsStatic { set; get; }
        public string ParentID { set; get; }
        public string ElementType { set; get; } = "edit_areas";
        public SeasonalFlagType SeasonalFlag { set; get; }

        public string DefaultVehicle {  set; get; }
        public bool  IsInvisibleVehicle { set; get; }
        public bool IsSelectable { get; set; }

        public event EventHandler LocalTransformChanged;

        public CollisionShape3D CreateCollider()
        {
            StaticBody3D MeshStat = new();
            CollisionShape3D Collider = new();
            Collider.Shape = new EditAreaRepresentative().CreateTrimeshShape();
            MeshStat.AddChild(Collider);
            AddChild(MeshStat);
            return Collider;
        }
        public void CreateInteractableRepresenative()
        {
            Mesh = new EditAreaRepresentative();
        }
        public void PlaceEditArea(XElement transform, XElement size)
        {
            Transform = StormworksTransformConverter.FromTransformElement(transform);
            Scale = new Vector3(float.Parse(size.Attribute("x")?.Value ?? "0"), float.Parse(size.Attribute("y")?.Value ?? "0"), float.Parse(size.Attribute("z")?.Value ?? "0"));
        }

        public void LoadFromXML(XElement element)
        {
            ID = element.Attribute("id")?.Value ?? "editarea";
            Name = ID;
            ParentID = element.Attribute("parent_id")?.Value ?? null;
            SeasonalFlag = (SeasonalFlagType)int.Parse(element.Attribute("seasonal_flags")?.Value ?? "0");
            GridSize = int.Parse(element.Attribute("grid_size")?.Value ?? "0");
            IsStatic = bool.Parse(element.Attribute("is_static")?.Value ?? "false");
            DefaultVehicle = element.Attribute("default_vehicle")?.Value ?? null;
            IsInvisibleVehicle = bool.Parse(element.Attribute("is_invisible_vehicle")?.Value ?? "false");

            var transform = element.Element("transform");
            var size = element.Element("size");

            PlaceEditArea(transform,size);
            CreateCollider();
            CreateInteractableRepresenative();
        }

        public XElement SerializeToXML()
        {
            return new XElement("edit_area",
                new XAttribute("id", Name),
                ParentID != null ? new XAttribute("parent_id", ParentID) : null,
                SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)SeasonalFlag) : null,
                GridSize != 0 ? new XAttribute("grid_size", GridSize) : null,
                IsStatic != false ? new XAttribute("is_static", IsStatic) : null,
                DefaultVehicle != null ? new XAttribute("default_vehicle", DefaultVehicle) : null,
                IsInvisibleVehicle != false ? new XAttribute("is_invisible_vehicle", IsInvisibleVehicle) : null,
                StormworksTransformConverter.ToTransformElement(this),
                new XElement("size",
                    new XAttribute("x",Scale.X),
                    new XAttribute("y", Scale.Y),
                    new XAttribute("z", Scale.Z)

                )
            );
        }
        public void GetPropertyTree(TreeItem specificRoot)
        {
            specificRoot.SetText(0, "Edit Area");

            TreeItem TreeIdentifier = specificRoot.CreateChild();
                TreeIdentifier.SetText(0, "ID");
                TreeIdentifier.SetText(1, Name);
                TreeIdentifier.SetEditable(1, true);

            TreeItem TreePID = specificRoot.CreateChild();
                TreePID.SetText(0, "Parent ID");
                TreePID.SetText(1, ParentID);
                TreePID.SetEditable(1, true);
            #region Scale Specific Tree
            TreeItem TreeScaleParent = specificRoot.CreateChild();
            TreeScaleParent.SetText(0, "Edit Area Size");
            TreeItem ScaleX = TreeScaleParent.CreateChild();
            ScaleX.SetText(1, Scale.X.ToString());
            ScaleX.SetText(0, "X");
            ScaleX.SetEditable(1, true);

            TreeItem ScaleY = TreeScaleParent.CreateChild();
            ScaleY.SetText(1, Scale.Y.ToString());
            ScaleY.SetText(0, "Y");
            ScaleY.SetEditable(1, true);

            TreeItem ScaleZ = TreeScaleParent.CreateChild();
            ScaleZ.SetText(1, Scale.Z.ToString());
            ScaleZ.SetText(0, "Z");
            ScaleZ.SetEditable(1, true);    
            #endregion


            TreeItem TreeGrid = specificRoot.CreateChild();
                TreeGrid.SetText(0, "Grid Size");
                TreeGrid.SetText(1, GridSize.ToString());
                TreeGrid.SetEditable(1, true);

            TreeItem TreeStatic = specificRoot.CreateChild();
                TreeStatic.SetText(0, "Is Static");
                TreeStatic.SetCellMode(1, TreeItem.TreeCellMode.Check);
                TreeStatic.SetChecked(1, IsStatic);
                TreeStatic.SetEditable(1, true);

            TreeItem TreeInvis = specificRoot.CreateChild();
                TreeInvis.SetText(0, "Is Invisible Vehicle");
                TreeInvis.SetCellMode(1, TreeItem.TreeCellMode.Check);
                TreeInvis.SetChecked(1, IsInvisibleVehicle);
                TreeInvis.SetEditable(1, true);




        }
        private enum TreeTypes
        {
            id,
            parentid,
            gridsize,
            isstatic,
            isinvis
        }
        public void HandleItemEdited(object editedItemObject, EventArgs _e)
        {
            var TreeItem = editedItemObject as TreeItem;
            var editedText = TreeItem.GetText(1);
            var editedBool = TreeItem.IsChecked(1);
            var TreeIndex = TreeItem.GetIndex();
            GD.Print(TreeItem.GetText(0));
            if (TreeItem.GetParent().GetText(0) != "Edit Area Size") // special handling since i have a tree in a tree
            {
                switch (TreeIndex)
                {
                    case (int)TreeTypes.id:
                        Name = editedText; break;
                    case (int)TreeTypes.parentid:
                        ParentID = editedText; break;
                    case (int)TreeTypes.gridsize:
                        GridSize = int.Parse(editedText); break;
                    case (int)TreeTypes.isstatic:
                        IsStatic = editedBool; break;
                    case (int)TreeTypes.isinvis:
                        IsInvisibleVehicle = editedBool; break;
                }
            }
            else
            {
                switch (TreeIndex) // 0 us x, 1 is y, 2 is z, little bit of magic numbers here but i really cant care to add another enum - working with these trees is = annoying.. 
                {
                    case 0:
                        Scale = new Vector3(float.Parse(editedText),Scale.Y,Scale.Z);
                        break;
                    case 1:
                        Scale = new Vector3(Scale.X, float.Parse(editedText), Scale.Z);
                        break;
                    case 2:
                        Scale = new Vector3(Scale.X, Scale.Y, float.Parse(editedText));
                        break;
                }
            }
        }
    }
}
