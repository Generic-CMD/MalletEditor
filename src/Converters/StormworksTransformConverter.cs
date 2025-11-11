using Godot;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Xml.Linq;

namespace Mallet.src.Converters
{
    public static class StormworksTransformConverter
    {
        /// <summary>
        /// Returns a <see cref="Transform3D"/> for the given <paramref name="transform"/> element.
        /// If the provided transform is null, the return is <see cref="Transform3D.Identity"/>
        /// </summary>
		/// <remarks>
		/// XElement should be in the format given by the <see cref="IntermediateTileXMLConverter"/>
		/// </remarks>
        /// <param name="transform"></param>
        
        //TODO: DEFAULT VALUES SHOULD BE COMPRESSED: SEE 01,22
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
        public static XElement ToTransformElement(Transform3D transform)
        {
            return new XElement("transform",
                //X Axis
                transform.Basis.Column0.X != 0 ? new XAttribute("m00", transform.Basis.Column0.X) : null,
                transform.Basis.Column0.Y != 0 ? new XAttribute("m01", transform.Basis.Column0.Y) : null,
                transform.Basis.Column0.Z != 0 ? new XAttribute("m02", transform.Basis.Column0.Z) : null,
                // Y Axis
                transform.Basis.Column1.X != 0 ? new XAttribute("m10", transform.Basis.Column1.X) : null,
                transform.Basis.Column1.Y != 0 ? new XAttribute("m11", transform.Basis.Column1.Y) : null,
                transform.Basis.Column1.Z != 0 ? new XAttribute("m12", transform.Basis.Column1.Z) : null,
                // Z Axis ^^ all three of these are rotational; interpreted back from godot friendly transform matrix
                transform.Basis.Column2.X != 0 ? new XAttribute("m20", transform.Basis.Column2.X) : null,
                transform.Basis.Column2.Y != 0 ? new XAttribute("m21", transform.Basis.Column2.Y) : null,
                transform.Basis.Column2.Z != 0 ? new XAttribute("m22", transform.Basis.Column2.Z) : null,
                // Position 
                transform.Origin.X != 0 ? new XAttribute("m30", transform.Origin.X) : null,
                transform.Origin.Y != 0 ? new XAttribute("m31", transform.Origin.Y) : null,
                transform.Origin.Z != 0 ? new XAttribute("m32", transform.Origin.Z) : null
            );

        }
    }
}
