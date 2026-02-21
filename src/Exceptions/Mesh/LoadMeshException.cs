using Godot;
using System;

namespace Mallet.src.Exceptions.Mesh
{
    public class LoadMeshException : Exception
    {
        public LoadMeshException(string message)
		 : base(message) 
		{ }
    }
}
