using Godot;
using Mallet.src.Abstract;
using System.Collections.Generic;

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
		public string Name { get; }
		private List<TransformedObject> TransformedObjects;
		//Use to define an editor action post-translate (Gizmo)
		public TransformAction(List<TransformedObject> movedObjects)
		{
			TransformedObjects = movedObjects;
			if (TransformedObjects.Count == 1)
			{
                Name = $"Transform Object: {TransformedObjects[0].MovedObject.Name}";
            }
			else
			{
				Name = $"Transform {TransformedObjects.Count} Objects";
			}
		}
		public void CaptureStartingTransforms()
		{
			
		}
		public void CaptureEndingTransforms()
		{

		}
		public void Perform()
		{
			foreach (TransformedObject transformedObject in TransformedObjects)
			{
				transformedObject.MovedObject.Transform = transformedObject.NewTransform;
			}
		}
		public void Restore()
		{
            foreach (TransformedObject transformedObject in TransformedObjects)
            {
                transformedObject.MovedObject.Transform = transformedObject.OldTransform;
            }
        }
		public void Clear() { } //Cleanup is handled by gc.
	}
}
