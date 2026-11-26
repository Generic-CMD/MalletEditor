using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using Godot;
using Mallet.src.Classes.Dialogs;
using Mallet.src.Classes.Editor;
using Mallet.src.Classes.ObjectModels;
using Mallet.src.Enum;
using Mallet.src.Extensions;
namespace Mallet.src.Classes.Editor
{
	[GlobalClass]
	public partial class MineralBrush : EditorBrush
	{
		public List<OreTypes> SelectedMinerals { get; set; } = new();
		[Export] MalletEditorServiceProvider EditorServiceProvider;
		[Export] private ActionManager actionManager;
		private MineralConfig config;
		protected override void InitializeBrush()
		{
			config = ToolWindow as MineralConfig;

			BindCommonFields(config.BrushSize, config.Density, config.BrushStrength);

			config.AddNodes.Pressed += () => ModeSelected = BrushMode.Add;
			config.EraseNodes.Pressed += () => ModeSelected = BrushMode.Erase;

			config.MineralList.MultiSelected += SelectionChanged;
		}

		private void SelectionChanged(long a , bool b)
		{
			SelectedMinerals.Clear();
			foreach (var selected in config.MineralList.GetSelectedItems())
			{
				var str = config.MineralList.GetItemText(selected);
				SelectedMinerals.Add(System.Enum.Parse<OreTypes>(str, ignoreCase:true));
			}
		}

		public override void UseTool()
		{
			switch (ModeSelected)
			{
				case BrushMode.Add:
					Add();
					break;

				case BrushMode.Erase:
					Erase();
					break;
			}
		}

        protected override void Add()
        {
	        if (SelectedMinerals.Count < 1) 
	        {
		        return;
	        }
            var brushCenter = new Vector2(BrushObject.GlobalPosition.X, BrushObject.GlobalPosition.Z);

            var random = new Random();
            var points = SamplePositions(random);

            foreach (var point in points)
            {
                var centered = point - new Vector2(BrushRadius, BrushRadius);

                var globalP = new Vector2(brushCenter.X + centered.X, brushCenter.Y + centered.Y);

                if (globalP.DistanceTo(brushCenter) >= BrushRadius) continue;
                var tile = EditorServiceProvider.GetTileFromPosition(globalP);

                var existingMinerals = NodeExtensions.FindNodeDescendantsInGroup(tile, "mineral_rocks");

                if (existingMinerals.Any(instance =>
                    {
	                    var mineral = (Node3D)instance;
	                    var globalOld = mineral.GlobalPosition;

	                    return globalP.DistanceTo(new Vector2(globalOld.X, globalOld.Z)) < Density;
                    }
	                    ))
                {
	                continue;
                }

                var brushCastPoint = new Vector3(globalP.X, 10000, globalP.Y);
                var hit = ShootDownwardRay(brushCastPoint);
                if (hit == null) continue;
				var normal = hit["normal"].AsVector3();
				var position =  hit["position"].AsVector3();
				var node = EditorServiceProvider.SpawnObjectInActiveTile(AddType.Mineral,tileoverride:tile) as StormworksMineral;
				var mineraltype = SelectedMinerals[random.Next(SelectedMinerals.Count)];

				node.OreType = (int)mineraltype;
				node.SetMineralMesh();
				node.GlobalPosition = position;
				var rotation = new Quaternion(Vector3.Up, normal);
				node.GlobalBasis = new Basis(rotation);
            }
        }

        protected override void Erase()
        {
            var flatBrush = new Vector3(BrushObject.GlobalPosition.X, 0, BrushObject.GlobalPosition.Z);
            List<Node3D> deletedList = new List<Node3D>();
            foreach (Node3D node in GetTree().GetNodesInGroup("mineral_rocks"))
            {

	            Vector3 globalPos = node.GlobalPosition;

	            Vector3 flatInstance = new Vector3(globalPos.X, 0, globalPos.Z);

	            if (flatInstance.DistanceTo(flatBrush) < BrushRadius)
	            {
		            deletedList.Add(node);
	            }
            }

            if (deletedList.Count < 1) return;
            DeleteAction deleteA = new(deletedList);
            deleteA.Redo();
            actionManager.Add(deleteA);
        }
	}
	
}

