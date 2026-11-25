using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Singletons;

namespace Mallet.src.Classes.ObjectModels
{
	public enum OreTypes
	{
		Coal,
		Iron,
		Aluminum,
		Gold,
		GoldRichDirt,
		Uranium
	}
	public partial class StormworksMineral :
		GenericStormworksObject,
		IStormworksLike,
		IStormworksLoadable<StormworksMineral>,
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementGroup { get; } = "mineral_rocks";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = true;
		public StormworksTileBase TileContainer { get; set; }
		public int AssetId { get; set; }
		#endregion
		#region ISelectable Properties Implementation
		public bool Selectable { get; set; } = true;
		public bool Locked { get; set; } = false;
		public bool Scalable { get; set; } = false;
		public event EventHandler LocalTransformChanged;
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		#endregion
		public StormworksMineral()
		{
			AddToGroup(ElementGroup);
		}


		public List<string> MineralFileNames = new List<string>
		{
			"deposits_coal_full","deposits_iron_high","deposits_aluminium_high","deposits_gold_full","deposits_gold_impure_full","deposits_uranium_high"
		};
		public int OreType { get; set; }
		private void BuildRepresentation()
		{
			// var size = new Vector3(5, 5, 5);
			// Mesh = new CylinderMesh()
			// {
			// 	TopRadius = 4f,
			// 	Height = 2f,
			// 	BottomRadius = 4f,
			// 	RadialSegments = 8,
			// 	Material = GD.Load<Material>("res://src/EditorMaterials/MineralMaterial.tres"),
			// };
			SetMineralMesh();
		}
		public void SetMineralMesh()
		{
			Mesh = StormworksMeshConverter.FromFile(Path.Join(EditorPreferences.StormworksSteamDirectory, "/rom/meshes/", $"{MineralFileNames[OreType]}.mesh"));
		}
		public static StormworksMineral CreateDefault()
		{
			var obj = new StormworksMineral()
			{
				Transform = Transform3D.Identity,
				OreType = (int)OreTypes.Coal,
			};
			obj.BuildRepresentation();
			return obj;
		}
		public XElement SerializeToXML()
		{
			var element = new XElement("rock");
			element.Add(
				OreType != 0 ? new XAttribute("ore_type", OreType) : null
			);
			return element;
		}
		public static StormworksMineral LoadFromXML(XElement xml)
		{
			var newMineral = new StormworksMineral()
			{
				OreType = (int?)xml.Attribute("ore_type") ?? 0
			};
			newMineral.BuildRepresentation();
			newMineral.PositionObject(xml.Element("transform"));
			return newMineral;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new StormworksPropertyExtension(this),
				new MineralPropertyExtension(this)
			);
		}
	}
}