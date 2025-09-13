using Godot;
using Mallet.src.Singletons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mallet.src.Classes.ObjectModels
{
	[GlobalClass]
	public partial class StormworksScene : Node3D
	{
		public override void _Ready()
		{
			// Load Tiles
			foreach (string tileFilename in ProjectData.Instance.Data.SelectedTiles)
			{

				StormworksTile NewTile = new(tileFilename);
				AddChild(NewTile);
				NewTile.LoadFromXML();
				NewTile.PositionTileByFile();

			}
			// Position them so they are center to the camera.
			float minX = float.MaxValue, maxX = float.MinValue;
			float minZ = float.MaxValue, maxZ = float.MinValue;
			foreach (Node3D tile in GetChildren())
			{
				minX = Mathf.Min(tile.Position.X, minX);
				maxX = Mathf.Max(tile.Position.X, maxX);
				minZ = Mathf.Min(tile.Position.Z, minZ);
				maxZ = Mathf.Max(tile.Position.Z, maxZ);
			}
			Position = new Vector3(-(minX + maxX) / 2, 0, (minZ + maxZ) / 2);
		}
		public void Save()
		{
			foreach (StormworksTile tile in GetChildren())
			{
				XDocument serializedTile = tile.SerializeToXML();
				
			}
		}
	}
}
