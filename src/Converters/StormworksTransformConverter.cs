using Godot;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Xml.Linq;

namespace Mallet.src.Converters
{
    public static class StormworksTransformConverter
    {
        /// <summary>
        /// Returns a Transform3D for the given <paramref name="transform"/> element.
        /// If the provided transform is null, the return is transform.Identity
        /// </summary>
        /// <param name="transform"></param>
        public static Transform3D FromTransformElement(XElement transform)
        {
            if (transform == null)
            {
                return Transform3D.Identity;
            }
            #region IdentifyTransforms
            float x = float.Parse(transform.Attribute("m30")?.Value ?? "0");
            float y = float.Parse(transform.Attribute("m31")?.Value ?? "0");
            float z = float.Parse(transform.Attribute("m32")?.Value ?? "0");

            float m00 = float.Parse(transform.Attribute("m00")?.Value ?? "0");
            float m01 = float.Parse(transform.Attribute("m01")?.Value ?? "0");
            float m02 = float.Parse(transform.Attribute("m02")?.Value ?? "0");
            float m10 = float.Parse(transform.Attribute("m10")?.Value ?? "0");
            float m11 = float.Parse(transform.Attribute("m11")?.Value ?? "0");
            float m12 = float.Parse(transform.Attribute("m12")?.Value ?? "0");
            float m20 = float.Parse(transform.Attribute("m20")?.Value ?? "0");
            float m21 = float.Parse(transform.Attribute("m21")?.Value ?? "0");
            float m22 = float.Parse(transform.Attribute("m22")?.Value ?? "0");
            #endregion

            Vector3 xAxis = new Vector3(m00, m01, m02);
            Vector3 yAxis = new Vector3(m10, m11, m12);
            Vector3 zAxis = new Vector3(m20, m21, m22);
            #region VectorInsurance
            if (xAxis == Vector3.Zero)
            {
                xAxis = Vector3.Right;
            }
            if (yAxis == Vector3.Zero)
            {
                yAxis = Vector3.Up;
            }
            if (zAxis == Vector3.Zero)
            {
                zAxis = Vector3.Back;
            }
            #endregion
            Basis basis = new Basis(xAxis, yAxis, zAxis);
            if (basis.Determinant() == 0)
            {
                basis = Basis.Identity;
            }

            Vector3 origin = new Vector3(x, y, z);
            return new Transform3D(basis, origin);
        }
        public static XElement ToTransformElement(Node3D Object)
        {
            Transform3D ObjectTransform = Object.Transform;
            return new XElement("transform",
                //X Axis
                ObjectTransform.Basis.Column0.X != 0 ? new XAttribute("m00", ObjectTransform.Basis.Column0.X) : null,
                ObjectTransform.Basis.Column0.Y != 0 ? new XAttribute("m01", ObjectTransform.Basis.Column0.Y) : null,
                ObjectTransform.Basis.Column0.Z != 0 ? new XAttribute("m02", ObjectTransform.Basis.Column0.Z) : null,
                // Y Axis
                ObjectTransform.Basis.Column1.X != 0 ? new XAttribute("m10", ObjectTransform.Basis.Column1.X) : null,
                ObjectTransform.Basis.Column1.Y != 0 ? new XAttribute("m11", ObjectTransform.Basis.Column1.Y) : null,
                ObjectTransform.Basis.Column1.Z != 0 ? new XAttribute("m12", ObjectTransform.Basis.Column1.Z) : null,
                // Z Axis ^^ all three of these are rotational; interpreted back from godot friendly transform matrix
                ObjectTransform.Basis.Column2.X != 0 ? new XAttribute("m20", ObjectTransform.Basis.Column2.X) : null,
                ObjectTransform.Basis.Column2.Y != 0 ? new XAttribute("m21", ObjectTransform.Basis.Column2.Y) : null,
                ObjectTransform.Basis.Column2.Z != 0 ? new XAttribute("m22", ObjectTransform.Basis.Column2.Z) : null,
                // Position 
                ObjectTransform.Origin.X != 0 ? new XAttribute("m30", ObjectTransform.Origin.X) : null,
                ObjectTransform.Origin.Y != 0 ? new XAttribute("m31", ObjectTransform.Origin.Y) : null,
                ObjectTransform.Origin.Z != 0 ? new XAttribute("m32", ObjectTransform.Origin.Z) : null
            );

        }
    }
}
