using Godot;
using System;

namespace Mallet.src.Exceptions.Mesh
{
    public class LoadMeshException : Exception
    {
        public LoadMeshException(string path,string message) : base($"An error occured while loading the mesh with filename: {path.GetFile()}\n{message}") { }
    }
}
