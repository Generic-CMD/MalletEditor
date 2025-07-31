using Godot;
using System;

public partial class GlobalSignals : Node
{
    [Signal]
    public delegate void NewSelectionEventHandler(string name, Node parent);
}
