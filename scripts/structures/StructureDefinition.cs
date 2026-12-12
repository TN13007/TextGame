using Godot;

/// <summary>
/// Defines the reusable data for a placeable structure type.
/// </summary>
[GlobalClass]
public partial class StructureDefinition : Resource
{
    /// <summary>
    /// Gets or sets the stable identifier used to distinguish this structure type.
    /// </summary>
    [Export]
    public string DefinitionId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name shown to players and in runtime feedback.
    /// </summary>
    [Export]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the scene used to create an instance of this structure.
    /// </summary>
    [Export]
    public PackedScene? StructureScene { get; set; }

    /// <summary>
    /// Gets or sets the number of grid cells occupied along each axis.
    /// </summary>
    [Export]
    public Vector2I Footprint { get; set; } = Vector2I.One;
}
