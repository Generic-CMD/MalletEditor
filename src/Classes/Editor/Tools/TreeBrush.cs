using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Mallet.src.Abstract;
using static System.Net.Mime.MediaTypeNames;


namespace Mallet.src.Classes.Editor
{

	[GlobalClass]
	public partial class TreeBrush : Node3D, IEditorTool
	{
		public enum TreeToolState
		{
			Add,
			Erase,
			None
		}
		public TreeToolState ModeSelected;
		public float BrushRadius { get; set; } = 1f;
		public float TreeDensity { get; set; } = 12f;
		public float TreeMinimumSize { get; set; } = 0.8f;
		public float TreeMaximumSize { get; set; } = 1.3f;
		public float MaxDepth { get; set; } = 1f;
		public float BrushStrength { get; set; } = 3f;
		private const float MinTreeDensity = 2f;
		[Export] public PanelContainer ToolWindow { get; set; }

		public bool Active { get; set; }

		public MeshInstance3D BrushObject { get; set; }
		private Window ConfigWindow { get; set; }
		private int attempts = 0;

		void BindFloatField(LineEdit field, Func<float> variable, Action<float> value)
		{
			field.TextSubmitted += (string text) =>
			{
				if (float.TryParse(text, out float number) && number >= 0) value(number);
				else field.Text = variable().ToString();
			};
		}

		public override void _Ready()
		{
			BrushObject = CreateBrushArea();

			TreeConfig config = ToolWindow as TreeConfig;


			BindFloatField(config.BrushSize, () => BrushRadius, v => BrushRadius = v);
			BindFloatField(config.PlantDepth, () => MaxDepth, v => MaxDepth = v);
			BindFloatField(config.Density, () => TreeDensity, v =>
			{
				TreeDensity = Mathf.Max(v, MinTreeDensity);
				config.Density.Text = TreeDensity.ToString();
			});
			BindFloatField(config.MinHeight, () => TreeMinimumSize, v => TreeMinimumSize = v);
			BindFloatField(config.MaxHeight, () => TreeMaximumSize, v => TreeMaximumSize = v);
			BindFloatField(config.BrushStrength, () => BrushStrength, v => BrushStrength = v);

			config.BrushSize.TextSubmitted += ChangeRadius;

			config.AddTrees.Pressed += () => ModeSelected = TreeToolState.Add;
			config.EraseTrees.Pressed += () => ModeSelected = TreeToolState.Erase;

		}

		public void FetchToolWindow()
		{
			ToolWindow.Visible = true;
		}
		private void ChangeRadius(string text)
		{

			var brush = BrushObject.Mesh as CylinderMesh;
			brush.BottomRadius = BrushRadius;
			brush.TopRadius = BrushRadius;

		}
		public void CloseToolWindow()
		{
			ToolWindow.Visible = false;
		}

		private float timeLast = 0f;
		public override void _Process(double delta)
		{
			timeLast += (float)delta;
			if (unhandledMouse && Input.IsActionPressed("mouse_left") && timeLast >= (0.09f / Mathf.Clamp(BrushStrength, 0.1f, 30f)))
			{
				if (!Active) return;
				UseTool();
				timeLast = 0f;
			}
		}

		private bool unhandledMouse = false;
		public override void _UnhandledInput(InputEvent @event)
		{
			if (@event is InputEventMouseMotion)
			{
				MoveBrushArea();
			}
			if (@event is InputEventMouseButton btn && btn.ButtonIndex == MouseButton.Left)
			{
				unhandledMouse = btn.Pressed;
			}

		}
		[Export] MalletEditorServiceProvider MalletEditorServiceProvider;
		public void MoveBrushArea()
		{
			var camera = GetViewport().GetCamera3D() as EditorCamera;
			var raycast = camera.MouseRay();
			if (raycast.Count == 0) return;
			
			BrushObject.Position = (Vector3)raycast["position"];
		}
	
		public MeshInstance3D CreateBrushArea()
		{
			MeshInstance3D MeshInstance = new();
			MeshInstance.Visible = false;

			MeshInstance.MaterialOverride = GD.Load<Material>("res://StormworksMaterials/Wireframe.tres");
			MeshInstance.Mesh = new CylinderMesh()
			{
				BottomRadius = BrushRadius,
				TopRadius = BrushRadius,
				Height = 100,
				CapTop = false,
				CapBottom = false,
				RadialSegments = 12,
			};
			BrushObject = MeshInstance;
			AddChild(MeshInstance);
			return MeshInstance;
		}

		public void SelectTool()
		{
			Active = true;
			BrushObject.Visible = true;
			FetchToolWindow();
		}

		public void DeselectTool()
		{
			Active = false;
			BrushObject.Visible = false;
			CloseToolWindow();
		}
		public void UseTool()
		{
			switch (ModeSelected)
			{
				case TreeToolState.Erase:
					EraseTrees();
					return;
				case TreeToolState.Add:
					AddTrees();
					return;
			}
		}
		public void AddTrees()
		{
			GD.Print("add trees ran");
			var brushCenter = new Vector2(BrushObject.GlobalPosition.X, BrushObject.GlobalPosition.Z);
			var random = new Random();
			var points = UniformPoissonDiskSampler.PoissonDiscSamplingAlgorithm(new Vector2(0, 0), new Vector2(BrushRadius * 2, BrushRadius * 2), min: TreeDensity)
				.OrderBy(_ => random.Next())
				.Take((int)BrushStrength)
				.ToList();
			var tileLists = new Dictionary<MultiMeshInstance3D, List<Transform3D>>();

			foreach (var point in points)
			{
				var centered = point - new Vector2(BrushRadius, BrushRadius);
				var globalP = new Vector2(brushCenter.X + centered.X, brushCenter.Y + centered.Y);

				if (globalP.DistanceTo(brushCenter) >= BrushRadius) continue;

				var tile = MalletEditorServiceProvider.GetTileFromPosition(globalP);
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
							newInstances.Add(t);
					}
					tileLists[trees] = newInstances;
				}

				var gt = trees.GlobalTransform;
				if (newInstances.Any(instance =>
				{
					var globalOld = gt * instance.Origin;
					return globalP.DistanceTo(new Vector2(globalOld.X, globalOld.Z)) < TreeDensity;
				})) continue;

				var brushCastPoint = new Vector3(globalP.X, 10000, globalP.Y);
				Vector3? hit = ShootDownwardRay(brushCastPoint);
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

		public void EraseTrees()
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
					Transform3D instanceTransform = multimesh.GetInstanceTransform(instance);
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
		private Vector3 RandomPointInRadius(float radius)
		{
			float angle = (float)(GD.Randf() * Mathf.Tau);
			float distance = radius * Mathf.Sqrt(GD.Randf());
			return new Vector3(Mathf.Cos(angle) * distance, 100, Mathf.Sin(angle) * distance) + BrushObject.GlobalPosition;
		}
		private Vector3? ShootDownwardRay(Vector3 origin)
		{
			var camera = GetViewport().GetCamera3D() as EditorCamera;
			var space = GetWorld3D().DirectSpaceState;
			var query = new PhysicsRayQueryParameters3D
			{
				From = origin,
				To = origin + new Vector3(0, -origin.Y - 1000, 0)
			};
			var exclude = new Godot.Collections.Array<Rid>();
			for (int i = 0; i < 32; i++)
			{
				query.Exclude = exclude;
				var result = space.IntersectRay(query);
				if (result.Count == 0) return null;
				if (!camera.IsHiddenTarget((Node)result["collider"])) return (Vector3)result["position"];
				exclude.Add((Rid)result["rid"]);
			}
			return null;
		}
	}
}