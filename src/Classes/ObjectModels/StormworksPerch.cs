using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Godot;
using Mallet.src.Abstract;
using Mallet.src.Enum;
using Mallet.src.Static;

namespace Mallet.src.Classes.ObjectModels
{
	public partial class StormworksPerch :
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

		private StormworksPerch() { }
		public static StormworksPerch LoadFromXML(XElement xml)
		{
			var perch = new StormworksPerch()
			{
				Id = xml.Attribute("id").Value,
				ParentId = xml?.Attribute("parent_id").Value ?? null
			};
			perch.Mesh = CreateObjectRepresentitive(new Vector3(1, 1, 1), "res://src/EditorMaterials/PerchMaterial.tres");
			return perch;
		}

			
		public IPropertyMenuExtension GetMenuExtension()
		{
			throw new NotImplementedException();
		}

		public XElement SerializeToXML()
		{
			throw new NotImplementedException();
		}

		static StormworksFire IStormworksLoadable<StormworksFire>.LoadFromXML(XElement xml)
		{
			throw new NotImplementedException();
		}
	}
}
