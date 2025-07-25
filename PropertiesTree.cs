using Godot;
using System;

public partial class PropertiesTree : Tree
{
    public override void _Ready()
    {
        var MeshProperties = CreateItem();
        MeshProperties.SetText(0,"Properties");
        SetColumnCustomMinimumWidth(1, 250);
        SetColumnCustomMinimumWidth(0, 150);
        var FileClass = CreateItem();
        FileClass.SetText(0, "File");

        var MeshId = CreateItem(FileClass);
        MeshId.SetText(0, "Mesh ID:");
        MeshId.SetText(1, "Placeholder");
        MeshId.SetEditable(1,true);

        var MeshPath = CreateItem(FileClass);
        MeshPath.SetText(0, ".Mesh Filepath: ");
        MeshPath.SetEditable(1, true);

        var PhysPath = CreateItem(FileClass);
        PhysPath.SetText(0, ".Phys Filepath: ");
        PhysPath.SetTooltipText(0, "If you do not provide a path, no Phys will be added");
        PhysPath.SetEditable(1, true);

        var Transform = CreateItem();
        Transform.SetText(0, "Transform");

        var Position = CreateItem(Transform);
        Position.SetText(0, "Position");

        var xp = CreateItem(Position);
        xp.SetText(0, "X");
        xp.SetEditable(1,true);

        var yp = CreateItem(Position);
        yp.SetText(0, "Y");
        yp.SetEditable(1, true);

        var zp = CreateItem(Position);
        zp.SetText(0, "Z");
        zp.SetEditable(1, true);

        var Rotation = CreateItem(Transform);
        Rotation.SetText(0, "Rotation");

        var xr = CreateItem(Rotation);
        xr.SetText(0, "X");
        xr.SetEditable(1, true);

        var yr = CreateItem(Rotation);
        yr.SetText(0, "Y");
        yr.SetEditable(1, true);

        var zr = CreateItem(Rotation);
        zr.SetText(0, "Z");
        zr.SetEditable(1, true);

        var Size = CreateItem(Transform);
        Size.SetText(0, "Scale");


        var xs = CreateItem(Size);
        xs.SetText(0, "X");
        xs.SetEditable(1, true);

        var ys = CreateItem(Size);
        ys.SetText(0, "Y");
        ys.SetEditable(1, true);

        var zs = CreateItem(Size);
        zs.SetText(0, "Z");
        zs.SetEditable(1, true);
    }
}
