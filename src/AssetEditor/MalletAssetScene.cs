using System;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Converters;
using Mallet.src.Extensions;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.Editor
{
    [GlobalClass]
    public partial class MalletAssetScene : Node3D
    {
        public override void _Ready()
        {
            AssetEditorState.TargetAssetChanged += LoadAsset;
        }

        private void LoadAsset(AssetObjectController AssetVariables)
        {
            ClearAsset();
            string path = $@"{AssetEditorState.AssetStorageDirectory}/{AssetVariables.Name}.malletasset";
            XDocument tileXML = IntermediateTileXMLConverter.FromStormworksRepresentation(path);
            StormworksTile.LoadFromXml(tileXML,false,AssetVariables.Name,this);
            AssetVariables.SaveAsset.Pressed += SaveAsset;
        }
        public void SaveAsset()
        {
            XDocument tileXml = AssetManager.CreateNewAssetXML("MALLETASSET", AssetEditorState.SelectedAsset.Name);
            XElement definition = tileXml.Element("definition");
            foreach (IStormworksLike stormworksObject in GetTree().GetNodesInGroup(Name))
            {
                XElement stormworksObjectXML = stormworksObject.SerializeToXML();
                if (stormworksObject.DefaultTransformSerialization)
                {
                    Transform3D localizedTransform = stormworksObject.GlobalTransform.LocalizeTransformPositionTo(GlobalTransform);
                    XElement transformElement = StormworksTransformConverter.ToTransformElement(localizedTransform);
                    stormworksObjectXML.Add(transformElement);
                }
                XElement rootForObject = definition.Element(stormworksObject.ElementType);
                rootForObject.Add(stormworksObjectXML);
            };
            tileXml.Save($"{AssetEditorState.AssetStorageDirectory}/{AssetEditorState.SelectedAsset.Name}.malletasset");
        }

        private void ClearAsset()
        {
            var Children = GetChildren();
            foreach (var Child in Children)
            {
                RemoveChild(Child);
                Child.QueueFree();
            }
        }
    }
}
