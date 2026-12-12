using System.Collections.Generic;
using Godot;

/// <summary>
/// Owns structure placement, removal and occupied-cell lookup for the world scene.
/// </summary>
public partial class StructurePlacementController : Node
{
    /// <summary>
    /// Gets or sets the scene path to the ground layer used to validate and position structures.
    /// </summary>
    [Export]
    public NodePath GroundLayerPath { get; set; } = new("../Ground");

    /// <summary>
    /// Gets or sets the scene path to the node that owns placed structure instances.
    /// </summary>
    [Export]
    public NodePath PlacedStructuresRootPath { get; set; } = new("../PlacedStructures");

    /// <summary>
    /// Gets or sets the structure definition used by the current build input.
    /// </summary>
    [Export]
    public StructureDefinition? DefaultStructureDefinition { get; set; }

    private readonly Dictionary<Vector2I, PlacedStructure> _structureByOccupiedCell = new();

    private TileMapLayer? _groundLayer;
    private Node2D? _placedStructuresRoot;
    private bool _isInitialized;

    /// <summary>
    /// Resolves the scene references assigned in the owning scene.
    /// </summary>
    public override void _Ready()
    {
        if (GroundLayerPath.IsEmpty() || PlacedStructuresRootPath.IsEmpty())
        {
            GD.PushError("StructurePlacementController requires non-empty GroundLayerPath and PlacedStructuresRootPath values.");
            return;
        }

        _groundLayer = GetNodeOrNull<TileMapLayer>(GroundLayerPath);
        _placedStructuresRoot = GetNodeOrNull<Node2D>(PlacedStructuresRootPath);

        if (_groundLayer is null)
        {
            GD.PushError($"StructurePlacementController could not find a TileMapLayer at '{GroundLayerPath}'.");
            return;
        }

        if (_placedStructuresRoot is null)
        {
            GD.PushError($"StructurePlacementController could not find a Node2D at '{PlacedStructuresRootPath}'.");
            return;
        }

        if (DefaultStructureDefinition is null)
        {
            GD.PushError("StructurePlacementController requires a DefaultStructureDefinition resource.");
            return;
        }

        _isInitialized = true;
    }

    /// <summary>
    /// Attempts to place the configured default structure at the supplied origin cell.
    /// </summary>
    /// <param name="originCell">The top-left grid cell for the structure footprint.</param>
    /// <returns>True when the structure is placed successfully.</returns>
    public bool TryPlaceStructure(Vector2I originCell)
    {
        if (DefaultStructureDefinition is null)
        {
            GD.PushError("Cannot place structure because DefaultStructureDefinition is not assigned.");
            return false;
        }

        return TryPlaceStructure(DefaultStructureDefinition, originCell);
    }

    /// <summary>
    /// Attempts to place a structure definition at the supplied origin cell.
    /// </summary>
    /// <param name="definition">The data describing the structure type to place.</param>
    /// <param name="originCell">The top-left grid cell for the structure footprint.</param>
    /// <returns>True when the structure is placed successfully.</returns>
    public bool TryPlaceStructure(StructureDefinition definition, Vector2I originCell)
    {
        if (!_isInitialized || _groundLayer is null || _placedStructuresRoot is null)
        {
            GD.PushError("Cannot place structure because StructurePlacementController is not initialized.");
            return false;
        }

        if (!IsDefinitionValid(definition))
        {
            GD.PushError("Cannot place structure because its definition is incomplete or has an invalid footprint.");
            return false;
        }

        if (!CanPlaceAt(definition, originCell))
        {
            return false;
        }

        Node structureNode = definition.StructureScene!.Instantiate();

        if (structureNode is not PlacedStructure placedStructure)
        {
            structureNode.Free();
            GD.PushError($"Structure scene for '{definition.DefinitionId}' must have a PlacedStructure root.");
            return false;
        }

        placedStructure.Initialize(definition, originCell);
        _placedStructuresRoot.AddChild(placedStructure);
        placedStructure.GlobalPosition = GetFootprintCenterWorldPosition(originCell, definition.Footprint);

        RegisterOccupiedCells(placedStructure);

        GD.Print($"Placed {definition.DisplayName} at cell: ({originCell.X}, {originCell.Y}).");
        return true;
    }

    /// <summary>
    /// Attempts to remove the structure occupying the supplied cell.
    /// Any cell occupied by a multi-cell structure can be used to remove the whole instance.
    /// </summary>
    /// <param name="cell">A grid cell occupied by the structure to remove.</param>
    /// <returns>True when a structure is found and queued for deletion.</returns>
    public bool TryRemoveStructure(Vector2I cell)
    {
        if (!_isInitialized)
        {
            GD.PushError("Cannot remove structure because StructurePlacementController is not initialized.");
            return false;
        }

        if (!_structureByOccupiedCell.TryGetValue(cell, out PlacedStructure? placedStructure))
        {
            GD.Print($"No structure exists at cell: ({cell.X}, {cell.Y}).");
            return false;
        }

        string displayName = placedStructure.Definition.DisplayName;
        UnregisterOccupiedCells(placedStructure);
        placedStructure.QueueFree();

        GD.Print($"Removed {displayName} from cell: ({cell.X}, {cell.Y}).");
        return true;
    }

    /// <summary>
    /// Finds the placed structure occupying the supplied cell.
    /// </summary>
    /// <param name="cell">The grid cell to query.</param>
    /// <param name="placedStructure">The structure occupying the cell, when one exists.</param>
    /// <returns>True when the cell is occupied by a placed structure.</returns>
    public bool TryGetStructureAtCell(Vector2I cell, out PlacedStructure? placedStructure)
    {
        if (!_isInitialized)
        {
            placedStructure = null;
            return false;
        }

        return _structureByOccupiedCell.TryGetValue(cell, out placedStructure);
    }

    private static bool IsDefinitionValid(StructureDefinition definition)
    {
        return !string.IsNullOrWhiteSpace(definition.DefinitionId) &&
            !string.IsNullOrWhiteSpace(definition.DisplayName) &&
            definition.StructureScene is not null &&
            definition.Footprint.X > 0 &&
            definition.Footprint.Y > 0;
    }

    private bool CanPlaceAt(StructureDefinition definition, Vector2I originCell)
    {
        for (int y = 0; y < definition.Footprint.Y; y++)
        {
            for (int x = 0; x < definition.Footprint.X; x++)
            {
                Vector2I cell = originCell + new Vector2I(x, y);

                if (_groundLayer!.GetCellSourceId(cell) == -1)
                {
                    GD.Print($"Cannot place {definition.DisplayName}: cell ({cell.X}, {cell.Y}) is outside the ground.");
                    return false;
                }

                if (_structureByOccupiedCell.ContainsKey(cell))
                {
                    GD.Print($"Cannot place {definition.DisplayName}: cell ({cell.X}, {cell.Y}) is occupied.");
                    return false;
                }
            }
        }

        return true;
    }

    private Vector2 GetFootprintCenterWorldPosition(Vector2I originCell, Vector2I footprint)
    {
        Vector2I lastCell = originCell + footprint - Vector2I.One;
        Vector2 firstCellCenter = _groundLayer!.MapToLocal(originCell);
        Vector2 lastCellCenter = _groundLayer.MapToLocal(lastCell);
        Vector2 footprintCenter = (firstCellCenter + lastCellCenter) / 2.0f;

        return _groundLayer.ToGlobal(footprintCenter);
    }

    private void RegisterOccupiedCells(PlacedStructure placedStructure)
    {
        for (int y = 0; y < placedStructure.Footprint.Y; y++)
        {
            for (int x = 0; x < placedStructure.Footprint.X; x++)
            {
                Vector2I cell = placedStructure.OriginCell + new Vector2I(x, y);
                _structureByOccupiedCell.Add(cell, placedStructure);
            }
        }
    }

    private void UnregisterOccupiedCells(PlacedStructure placedStructure)
    {
        for (int y = 0; y < placedStructure.Footprint.Y; y++)
        {
            for (int x = 0; x < placedStructure.Footprint.X; x++)
            {
                Vector2I cell = placedStructure.OriginCell + new Vector2I(x, y);

                if (_structureByOccupiedCell.TryGetValue(cell, out PlacedStructure? currentStructure) &&
                    currentStructure == placedStructure)
                {
                    _structureByOccupiedCell.Remove(cell);
                }
            }
        }
    }
}
