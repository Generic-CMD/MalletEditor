using Godot;
using System;

public partial class StartScreenOrbit : Camera3D
{
    private Node3D target;
    private Node3D orbitparent;
    float YRotation;
    public override void _Ready()
    {
        orbitparent = GetParent<Node3D>();
        target = GetNode<Node3D>("/root/root/cameraMain/target");
    }
    public override void _PhysicsProcess(double delta)
    {

        YRotation += 0.4f * (float)delta;
        orbitparent.Rotation = new Vector3(-70, YRotation, 0);
    }
}
