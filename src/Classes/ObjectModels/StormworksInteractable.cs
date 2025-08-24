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
using SystemEnum = System.Enum;

namespace Mallet.src.Classes.ObjectModels
{
    internal partial class StormworksInteractable : MeshInstance3D, IStormworksLike, ISelectable
    {
        public bool IsSelectable { get; set; } = true;
        public string ParentID { get; set; }
        public string ID { get; set; }
        public string Label { get; set; }
        public InteractableTypes InteractType { get; set; }
        public string TargetObjectID { get; set; }
        public string ElementType { get; set; } = "interactables";
        public SeasonalFlagType SeasonalFlag { get; set; }
        internal partial class InteractableRepresentative : BoxMesh
        {
            internal InteractableRepresentative()
            {
                Size = new Vector3(1, 1, 1);
                Material = GD.Load<StandardMaterial3D>(@"res://EditorMaterials/InteractableMaterial.tres");
            }
        }

        public event EventHandler LocalTransformChanged;

        public void CreateInteractableRepresenative()
        {
            Mesh = new InteractableRepresentative();
        }
        public CollisionShape3D CreateCollider()
        {
            StaticBody3D MeshStat = new();
            CollisionShape3D Collider = new();
            Collider.Shape = new InteractableRepresentative().CreateTrimeshShape();
            MeshStat.AddChild(Collider);
            AddChild(MeshStat);
            return Collider;

        }

        public void PlaceInteractable(XElement transform, XElement size)
        {
            Transform = StormworksTransformConverter.FromTransformElement(transform);
            Scale = new Vector3(float.Parse(size.Attribute("x")?.Value ?? "0"), float.Parse(size.Attribute("y")?.Value ?? "0" ), float.Parse(size.Attribute("z")?.Value ?? "0"));
        }

        public void LoadFromXML(XElement element)
        {
            ID = element.Attribute("id")?.Value ?? "interactable";
            Name = ID;
            TargetObjectID = element.Attribute("target_object_id")?.Value ?? null;
            Label = element.Attribute("label")?.Value ?? string.Empty;
            var InteractInt = int.Parse(element.Attribute("interact_type")?.Value ?? "0");
            InteractType = (InteractableTypes)InteractInt;

            var transform = element.Element("transform");
            var size = element.Element("size");

            

            CreateInteractableRepresenative();
            CreateCollider();
            PlaceInteractable(transform, size);
        }

        public XElement SerializeToXML()
        {
            return new XElement("interactable",
                new XAttribute("id", Name),
                ParentID != null ? new XAttribute("parent_id", ParentID) : null,
                SeasonalFlag != SeasonalFlagType.None ? new XAttribute("seasonal_flags", (int)SeasonalFlag) : null,
                TargetObjectID != null ? new XAttribute("target_object_id", TargetObjectID) : null,
                Label != string.Empty ? new XAttribute("label", Label) : null,
                InteractType != InteractableTypes.Mechanical ? new XAttribute("interact_type", (int)InteractType) : null,
                StormworksTransformConverter.ToTransformElement(this),
                new XElement("size",
                    new XAttribute("x", Scale.X),
                    new XAttribute("y", Scale.Y),
                    new XAttribute("z", Scale.Z)

                )
            );
        }

        public void GetPropertyTree(TreeItem specificRoot)
        {
            specificRoot.SetText(0, "Interactable");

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
            TreeScaleParent.SetText(0, "Interactable Size");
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

            TreeItem TreeLabel = specificRoot.CreateChild();
            TreeLabel.SetText(0, "Display Label");
            TreeLabel.SetText(1, Label);
            TreeLabel.SetEditable(1, true);

            TreeItem TreeTarget = specificRoot.CreateChild();
            TreeTarget.SetText(0, "Target Object ID");
            TreeTarget.SetText(1, TargetObjectID);
            TreeTarget.SetEditable(1, true);

            TreeItem TreeInteract = specificRoot.CreateChild();
            TreeInteract.SetText(0, "Interact Type");
            TreeInteract.SetCellMode(1, TreeItem.TreeCellMode.Range);
            TreeInteract.SetRange(1, (int)InteractType);
            TreeInteract.SetText(1, "Mechanical,Sleep,Workbench,Purchase,Wardrobe");
            TreeInteract.SetEditable(1, true);
        }
        private enum TreeTypes
        {
            id,
            parentid,
            displaylabel,
            targetobjectid,
            interacttype
        }

        public void HandleItemEdited(object editedItemObject, EventArgs _e)
        {
            var TreeItem = editedItemObject as TreeItem;
            var editedText = TreeItem.GetText(1);
            var TreeIndex = TreeItem.GetIndex();
            if (TreeItem.GetParent().GetText(0) != "Interactable Size") // special handling since i have a tree in a tree
            {
                switch (TreeIndex)
                {
                    case (int)TreeTypes.id:
                        Name = editedText;
                        ID = editedText;
                        break;
                    case (int)TreeTypes.parentid:
                        ParentID = editedText;
                        break;
                    case (int)TreeTypes.displaylabel:
                        Label = editedText;
                        break;
                    case (int)TreeTypes.targetobjectid:
                        TargetObjectID = editedText;
                        break;
                    case (int)TreeTypes.interacttype:
                        GD.Print($"Edited Text: {editedText}");
                        InteractType = (InteractableTypes)TreeItem.GetRange(1);

                        break;
                }
            }
            else
            {
                switch (TreeIndex) // 0 us x, 1 is y, 2 is z, little bit of magic numbers here but i really cant care to add another enum - working with these trees is = annoying.. 
                {
                    case 0:
                        Scale = new Vector3(float.Parse(editedText), Scale.Y, Scale.Z);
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
