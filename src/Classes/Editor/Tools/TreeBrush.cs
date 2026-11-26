
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Mallet.src.Classes.Editor
{
    [GlobalClass]
    public partial class TreeBrush : EditorBrush
    {
        public float TreeMinimumSize { get; set; } = 0.8f;
        public float TreeMaximumSize { get; set; } = 1.3f;
        public float MaxDepth { get; set; } = 1f;
        [Export] MalletEditorServiceProvider EditorServiceProvider;
        protected override void InitializeBrush()
        {
            TreeConfig config = ToolWindow as TreeConfig;

            BindCommonFields(config.BrushSize, config.Density, config.BrushStrength);

            BindFloatField(config.PlantDepth, () => MaxDepth, v => MaxDepth = v);

            BindFloatField(config.MinHeight, () => TreeMinimumSize, v => TreeMinimumSize = v);

            BindFloatField(config.MaxHeight, () => TreeMaximumSize, v => TreeMaximumSize = v);

            config.AddTrees.Pressed += () => ModeSelected = BrushMode.Add;
            config.EraseTrees.Pressed += () => ModeSelected = BrushMode.Erase;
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
            var brushCenter = new Vector2(BrushObject.GlobalPosition.X, BrushObject.GlobalPosition.Z);

            var random = new Random();
            var points = SamplePositions(random);

            var tileLists = new Dictionary<MultiMeshInstance3D, List<Transform3D>>();

            foreach (var point in points)
            {
                var centered = point - new Vector2(BrushRadius, BrushRadius);

                var globalP = new Vector2(brushCenter.X + centered.X, brushCenter.Y + centered.Y);

                if (globalP.DistanceTo(brushCenter) >= BrushRadius) continue;

                var tile = EditorServiceProvider.GetTileFromPosition(globalP);
                var trees = tile?.GetNodeOrNull<MultiMeshInstance3D>("TileTrees");

                if (trees == null) continue;

                if (!tileLists.TryGetValue(trees, out var newInstances))
                {
                    newInstances = new List<Transform3D>();

                    var existing = trees.Multimesh;

                    for (int i = 0; i < existing.InstanceCount; i++)
                    {
                        var t = existing.GetInstanceTransform(i);

                        if (t.Basis.Scale != Vector3.Zero)
                        {
	                        newInstances.Add(t);
                        }

                    }

                    tileLists[trees] = newInstances;
                }

                var gt = trees.GlobalTransform;

                if (newInstances.Any(instance =>
                {
                    var globalOld = gt * instance.Origin;
                    return globalP.DistanceTo(new Vector2(globalOld.X, globalOld.Z)) < Density;
                })) continue;

                var brushCastPoint = new Vector3(globalP.X, 10000, globalP.Y);
                Vector3? hit = ShootDownwardRay(brushCastPoint)["position"].AsVector3();

                if (hit == null) continue;

                var doubleRandom = random.NextDouble();

                float randomDepth = (float)(0.1 + (doubleRandom * (MaxDepth - 0.1)));

                Vector3 localCast = trees.ToLocal(hit.Value);
                localCast += new Vector3(0, -randomDepth, 0);

                doubleRandom = random.NextDouble();

                float randomSize = (float)(TreeMinimumSize + (doubleRandom * (TreeMaximumSize - TreeMinimumSize)));

                var scaledBasis = Basis.Identity.Scaled(new Vector3(randomSize, randomSize, randomSize));

                newInstances.Add(new Transform3D(scaledBasis, localCast));
            }

            foreach (var (trees, instances) in tileLists)
            {
                trees.Multimesh.InstanceCount = instances.Count;

                for (int i = 0; i < instances.Count; i++)
                {
                    trees.Multimesh.SetInstanceTransform(i, instances[i]);
                }
            }
        }

        protected override void Erase()
        {
            var flatBrush = new Vector3(BrushObject.GlobalPosition.X, 0, BrushObject.GlobalPosition.Z);
            foreach (var node in GetTree().GetNodesInGroup("trees"))
            {
                if (node is not MultiMeshInstance3D trees) continue;
                var multimesh = trees.Multimesh;
                var surviving = new List<Transform3D>();
                bool removedAny = false;
                for (int instance = 0; instance < multimesh.InstanceCount; instance++)
                {
                    Transform3D instanceTransform =
                        multimesh.GetInstanceTransform(instance);

                    Vector3 globalPos = trees.ToGlobal(instanceTransform.Origin);

                    Vector3 flatInstance = new Vector3(globalPos.X, 0, globalPos.Z);

                    if (flatInstance.DistanceTo(flatBrush) > BrushRadius)
                    {
                        surviving.Add(instanceTransform);
                    }
                    else
                    {
                        removedAny = true;
                    }
                }

                if (!removedAny) continue;

                multimesh.InstanceCount = surviving.Count;

                for (int i = 0; i < surviving.Count; i++)
                {
                    multimesh.SetInstanceTransform(i, surviving[i]);
                }
            }
        }
    }
}
