using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mallet.src.Classes.PropertyMenu.Extensions
{
    public class SpotLightPropertyExtension : IPropertyMenuExtension
    {
        private readonly StormworksSpotLight AttachedLight;
        private TreeItem SetColorButtonContainer;
        private enum TreeItems
        {
            ColorButton,
            Range,
            FieldOfView,
            Id
        }
        public SpotLightPropertyExtension(StormworksSpotLight spotlight)
        {
            AttachedLight = spotlight;
        }
        public void GetPropertyExtension(TreeItem extensionRoot)
        {
            extensionRoot.SetText(0, "Spot Light");
            SetColorButtonContainer = extensionRoot.CreateChild();
            SetColorButtonContainer.SetText(0, "Set Color");
            SetColorButtonContainer.SetEditable(0, false);
            //TODO: Texture fix
            SetColorButtonContainer.AddButton(0, (Texture2D)GD.Load("res://icons/color_icon.svg"));

            TreeItem TreeRange = extensionRoot.CreateChild();
            TreeRange.SetText(0, "Range");
            TreeRange.SetText(1, AttachedLight.LightRange.ToString());
            TreeRange.SetEditable(1, true);

            TreeItem TreeFOV = extensionRoot.CreateChild();
            TreeFOV.SetText(0, "FOV");
            TreeFOV.SetText(1, AttachedLight.LightFOV.ToString());
            TreeFOV.SetEditable(1, true);

            TreeItem LightIdentifier = extensionRoot.CreateChild();
            LightIdentifier.SetText(0, "ID");
            LightIdentifier.SetText(1, AttachedLight.Name);
            LightIdentifier.SetEditable(1, true);
        }
        private Action<Color> SetColorCallback => (Color newColor) => {
            AttachedLight.Color = newColor;
            AttachedLight.GenerateRepresentation();
        };
        public void HandleButtonClicked(TreeItem clickedButton, long column, long id, long mouseButtonIndex)
        {
            if (clickedButton == SetColorButtonContainer)
            {
                var colorPicker = (ColorPickerWindow)ResourceLoader.Load<PackedScene>("res://src/GodotScenes/ColorPickerWindow.tscn").Instantiate();
                colorPicker.Callback = SetColorCallback;
                colorPicker.StartingColor = AttachedLight.Color;
                AttachedLight.GetTree().Root.AddChild(colorPicker);
            }
        }
        public void HandleItemEdited(object extensionItemObject, EventArgs _) 
        {
            var editedItem = extensionItemObject as TreeItem;
            int index = editedItem.GetIndex();
            string editedText = editedItem.GetText(1);
            switch ((TreeItems)index)
            {
                case TreeItems.Id:
                    AttachedLight.Name = editedText;
                    break;
                case TreeItems.Range:
                    float newRange;
                    bool parseRangeSuccess = float.TryParse(editedText, out newRange);
                    if (!parseRangeSuccess)
                    {
                        //Reset if invalid.
                        editedItem.SetText(1,AttachedLight.LightRange.ToString());
                        break;
                    }
                    AttachedLight.LightRange = newRange;
                    //TODO: This should be handled by something like a "SetRange" method or a setter on LightRange
                    AttachedLight.GenerateRepresentation();
                    break;
                case TreeItems.FieldOfView:
                    float newFov;
                    bool parseFovSuccess = float.TryParse(editedText, out newFov);
                    if (!parseFovSuccess)
                    {
                        //Reset if invalid.
                        editedItem.SetText(1, AttachedLight.LightFOV.ToString());
                        break;
                    }
                    AttachedLight.LightFOV = newFov;
                    AttachedLight.GenerateRepresentation();
                    break;
            }
            AttachedLight.GenerateRepresentation();
        }
    }
}
