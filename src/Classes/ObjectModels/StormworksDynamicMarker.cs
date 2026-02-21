using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Classes.Tile;
using Mallet.src.Converters;
using Mallet.src.Enum;
using Mallet.src.Singletons;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public enum ItemTypes
	{
		Crate = 0,
		Ball = 4,
		Television = 5,
		Chair = 9,
		FoodTrolley = 10,
		MedTrolley = 11,
		OfficeChair = 13,
		Book = 14,
		Bottle = 15,
		FryingPan = 16,
		Mug = 17,
		Saucepan = 18,
		OfficeStool = 19,
		Telescope = 20,
		Log = 21,
		BinTrashcan = 22,
		Book2 = 23,
		BlueBarrel = 25,
		BuoyancyRing = 26,
		Container = 27,
		GasCanister = 28,
		Pallet = 29,
		StorageBin = 30,
		Extinguisher = 31,
		ToolTrolley = 32,
		Cafetiere = 33,
		ToolsDrawer = 34,
		GlassCup = 35,
		Microwave = 36,
		Plate = 37,
		ClosedBox = 38,
		OpenBox = 39,
		DeskLamp = 40,
		EraserBoard = 41,
		Folder = 42,
		Funnel = 43,
		Lamp = 44,
		Microscope = 45,
		Notebook = 46,
		MarkerPen = 47,
		Pencil = 48,
		Scales = 49,
		ScienceBeaker = 50,
		ScienceGraduatedCylinder = 51,
		ScienceFlask = 52,
		Tub1 = 53,
		Tub2 = 54,
		FileStack = 55,
		ToxicBarrel = 56
	}


	public partial class StormworksDynamicMarker : 
		GenericStormworksObject, //TODO: refactor to show meshes of these objects: would no longer be a generic SW object
		IStormworksLike,
		IStormworksLoadable<StormworksDynamicMarker>, 
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "meshes";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = true;
		public StormworksTileBase TileContainer { get; set; }
		public bool IsInAsset { get; set; }
		public string AssetName { get; set; }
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

		public List<ItemTypes> ItemTypeTranslation = new List<ItemTypes>
		{
			ItemTypes.Crate,
			ItemTypes.Ball,
			ItemTypes.Television,
			ItemTypes.Chair,
			ItemTypes.FoodTrolley,
			ItemTypes.MedTrolley,
			ItemTypes.OfficeChair,
			ItemTypes.Book,
			ItemTypes.Bottle,
			ItemTypes.FryingPan,
			ItemTypes.Mug,
			ItemTypes.Saucepan,
			ItemTypes.OfficeStool,
			ItemTypes.Telescope,
			ItemTypes.Log,
			ItemTypes.BinTrashcan,
			ItemTypes.Book2,
			ItemTypes.BlueBarrel,
			ItemTypes.BuoyancyRing,
			ItemTypes.Container,
			ItemTypes.GasCanister,
			ItemTypes.Pallet,
			ItemTypes.StorageBin,
			ItemTypes.Extinguisher,
			ItemTypes.ToolTrolley,
			ItemTypes.Cafetiere,
			ItemTypes.ToolsDrawer,
			ItemTypes.GlassCup,
			ItemTypes.Microwave,
			ItemTypes.Plate,
			ItemTypes.ClosedBox,
			ItemTypes.OpenBox,
			ItemTypes.DeskLamp,
			ItemTypes.EraserBoard,
			ItemTypes.Folder,
			ItemTypes.Funnel,
			ItemTypes.Lamp,
			ItemTypes.Microscope,
			ItemTypes.Notebook,
			ItemTypes.MarkerPen,
			ItemTypes.Pencil,
			ItemTypes.Scales,
			ItemTypes.ScienceBeaker,
			ItemTypes.ScienceGraduatedCylinder,
			ItemTypes.ScienceFlask,
			ItemTypes.Tub1,
			ItemTypes.Tub2,
			ItemTypes.FileStack,
			ItemTypes.ToxicBarrel
		};

		public List<string> ItemFileNames = new List<string> //HACK: no need to remake this list for every single dynamic marker.. this will go into whatever resource server implementation we end up with
		{
				"crate",
				"basketball",
				"tv",
				"chair_01",
				"trolley_food",
				"trolley_medical",
				"prop_chair_office",
				"prop_book",
				"prop_bottle",
				"prop_fryingpan",
				"prop_mug",
				"prop_saucepan",
				"prop_stool_office",
				"prop_telescope",
				"prop_wood",
				"prop_bin",
				"prop_book_02",
				"prop_barrel_blue",
				"prop_buoyancy_ring",
				"prop_container",
				"prop_gas_cannisters",
				"prop_pallet",
				"prop_storage_bin",
				"prop_extinguisher",
				"prop_trolley_tools",
				"prop_cafetiere",
				"prop_drawers_tools",
				"prop_glass",
				"prop_microwave",
				"prop_plate",
				"prop_box_closed",
				"prop_box_open",
				"prop_desk_lamp",
				"prop_eraser_board",
				"prop_folder",
				"prop_funnel",
				"prop_lamp",
				"prop_microscope",
				"prop_notebook",
				"prop_pen_marker",
				"prop_pencil",
				"prop_scales",
				"prop_science_beaker",
				"prop_science_cylinder",
				"prop_science_flask",
				"prop_tub_01",
				"prop_tub_02",
				"prop_filestack",
				"prop_toxic_barrel"
		};
		private StormworksDynamicMarker()
		{
			AddToGroup(ElementType);
		}
		//Stormworks Fire properties
		public ItemTypes ItemType { get; set; }
		public XElement SerializeToXML()
		{
			var newElement = new XElement("dynamic_marker");
			newElement.Add(
				(int)ItemType != 0 ? new XAttribute("item_type", (int)ItemType) : null
			);
			return newElement;
		}
		public static StormworksDynamicMarker LoadFromXML(XElement xml)
		{
			var objectID = xml.Attribute("id").Value;
			var newElement = new StormworksDynamicMarker()
			{
				Id = objectID,
				Name = objectID,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				ItemType = (ItemTypes)(xml.Attribute("item_type")?.Value.ToInt() ?? 0)
			};
			//newElement.Mesh = CreateObjectRepresentitive(new Vector3(1, 1, 1), "res://src/EditorMaterials/DynamicMarkerMaterial.tres");
			newElement.SetMarkerMesh();
			//TODO: Resource server ^^
			newElement.PositionObject(xml.Element("transform"));
			return newElement;
		}

		public void SetMarkerMesh()
		{
			Mesh = StormworksMeshConverter.FromFile(Path.Join(EditorPreferences.StormworksSteamDirectory, "/rom/meshes/", $"{ItemFileNames[ItemTypeTranslation.IndexOf(ItemType)]}.mesh"));
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new DynamicMarkerPropertyExtension(this)
			);
		}
	}
}
