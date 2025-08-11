using Godot;
using Mallet.src.Abstract;
using System.Collections.Generic;
using System.Linq;

namespace Mallet.src.Classes.Editor
{
	public struct TransformedObject(Node3D movedObject, Transform3D oldTransform, Transform3D newTransform)
	{
		internal Node3D MovedObject = movedObject;
		internal Transform3D OldTransform = oldTransform;
		internal Transform3D NewTransform = newTransform;
	}
	//THIS CLASS IS POSTMORTEM, CONSTRUCT AFTER THE TRANSLATE HAS TAKEN PLACE (because gizmo.)
	public class TransformAction : IEditorAction
	{
		public string Name { get; private set; }
		//Is this action instance ready to be used for reverisons and performs? (Post-translation)
		public bool Ready { get; private set; } = false;
		private List<TransformedObject> TransformedObjects;
		//Use to define an editor action post-translate (Gizmo)
		public void CaptureStartingTransforms(List<Node3D> startingPositionObjects)
		{
            foreach (Node3D startingTransformObject in startingPositionObjects)
            {
				TransformedObject transformedObject = new TransformedObject()
				{
					MovedObject = startingTransformObject,
					OldTransform = startingTransformObject.Transform
				};
            }
        }
		public void CaptureEndingTransforms(List<Node3D> endingPositionObjects)
		{
			foreach (Node3D transformedObject in endingPositionObjects)
			{
				TransformedObject previousCapture = TransformedObjects.First((TransformedObject transformed) =>
					transformed.MovedObject == transformedObject
				);
				previousCapture.NewTransform = transformedObject.Transform;
			}
			Ready = true;
		}
		public void Redo()
		{
			foreach (TransformedObject transformedObject in TransformedObjects)
			{
				transformedObject.MovedObject.Transform = transformedObject.NewTransform;
			}
		}
		public void Undo()
		{
            foreach (TransformedObject transformedObject in TransformedObjects)
            {
                transformedObject.MovedObject.Transform = transformedObject.OldTransform;
            }
        }
		public void Clear() { } //Cleanup is handled by gc. (or so I HOPE!)
	}
}
