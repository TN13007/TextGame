using Godot;

/// <summary>
/// Represents one structure instance that has been placed in the world.
/// </summary>
public partial class PlacedStructure : Node2D
{
    /// <summary>
    /// Gets the shared definition used to create this instance.
    /// </summary>
    public StructureDefinition Definition { get; private set; } = null!;

    /// <summary>
    /// Gets the top-left cell of this structure's footprint.
    /// </summary>
    public Vector2I OriginCell { get; private set; }

    /// <summary>
    /// Gets the footprint copied from the definition when this instance is initialized.
    /// </summary>
    public Vector2I Footprint { get; private set; } = Vector2I.One;

    /// <summary>
    /// Initializes this instance with its definition and grid location.
    /// </summary>
    /// <param name="definition">The reusable data that defines this structure type.</param>
    /// <param name="originCell">The top-left cell occupied by this instance.</param>
    public void Initialize(StructureDefinition definition, Vector2I originCell)
    {
        Definition = definition;
        OriginCell = originCell;
        Footprint = definition.Footprint;
        Name = $"{definition.DefinitionId}_{originCell.X}_{originCell.Y}";
    }
}
