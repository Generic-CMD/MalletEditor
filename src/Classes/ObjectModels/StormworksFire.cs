using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Classes.PropertyMenu;
using Mallet.src.Classes.PropertyMenu.Extensions;
using Mallet.src.Enum;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksFire : 
		GenericStormworksObject, 
		IStormworksLike,
		IStormworksLoadable<StormworksFire>, 
		ISelectable
	{
		#region IStormworksLike Properties Implementation
		public string ElementType { get; } = "fires";
		public string ParentId { get; set; }
		public string Id { get; set; }
		public SeasonalFlagType SeasonalFlag { get; set; } = SeasonalFlagType.None;
		public bool DefaultTransformSerialization { get; } = true;
		public StormworksLoadable LoadableContainer { get; set; }
		public bool IsInAsset { get; set; }
		public string AssetName { get; set; }
		#endregion

		#region ISelectable Properties Implementation
		public bool IsSelectable { get; set; } = true;

		public event EventHandler LocalTransformChanged;
		public override void _Notification(int what)
		{
			if (what == NotificationLocalTransformChanged)
			{
				LocalTransformChanged?.Invoke(this, EventArgs.Empty);
			}
		}
		#endregion

		//Stormworks Fire properties
		private StormworksFire()
		{
			AddToGroup(ElementType);
		}
		public float Magnitude { get; set; }
		public float Size { get; set; }
		public XElement SerializeToXML()
		{
			var fireElement = new XElement("fire");
			fireElement.Add(
				Magnitude != 0 ? new XAttribute("magnitude", Magnitude) : null,
				Size != 0 ? new XAttribute("Size", Size) : null
			);
			return fireElement;
		}
		public static StormworksFire LoadFromXML(XElement xml)
		{
			var newFire = new StormworksFire()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml.Attribute("parent_id")?.Value ?? null,
				Magnitude = (float?)xml.Attribute("magnitude") ?? 0f,
				Size = (float?)xml.Attribute("size") ?? 0f,
			};
			newFire.Mesh = CreateObjectRepresentitive(new Vector3(newFire.Size, newFire.Magnitude, newFire.Size), "res://src/EditorMaterials/FireMaterial.tres");
			return newFire;
		}
		public PropertyExtensionGroup GetMenuExtension()
		{
			return new PropertyExtensionGroup(
				new FirePropertyExtension(this)
			);
		}
	}
}
