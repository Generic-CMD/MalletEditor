using System;

/// <summary>
/// Exception for when a Exported Node link is not assigned.
/// </summary>
public class MissingNodeReferenceException : Exception
{
	/// <summary>
	/// Create a new exception with helpful message using <paramref name="node_descriptive_name"/>.
	/// </summary>
	/// <param name="node_descriptive_name"></param>
	public MissingNodeReferenceException(string node_descriptive_name)
	 : base($"Missing reference to {node_descriptive_name}! Assign it in the Godot Inspector for this object.")
	{ }
}