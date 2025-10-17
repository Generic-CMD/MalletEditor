using Godot;
using Mallet.src.Classes.ObjectModels;
using System;
using System.Xml.Linq;

[GlobalClass]
public partial class AssetEditorRoot : Node3D
{
	private StormworksTile AssetTile;
	public override void _Ready()
	{

	}
	public XDocument SaveAsset(string AssetType, string AssetName)
	{
		XDocument tileXml = AssetTile.SerializeToXML();
		//Add Mallet Asset Data
		var DataElement = new XElement("MalletData");
		DataElement.Add(new XElement("Type", AssetType));
		DataElement.Add(new XElement("Name", AssetName));
		tileXml.Root.Add(DataElement);
		return tileXml;
	}
	public void LoadAsset()
	{

	}
}
