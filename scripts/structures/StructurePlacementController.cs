using System.Collections.Generic;
using Godot;

/// <summary>
/// Owns structure placement, removal and occupied-cell lookup for the world scene.
/// </summary>
public partial class StructurePlacementController : Node2D
{
    /// <summary>
    /// Gets or sets the structure definition used by the current build input.
    /// </summary>
    [Export]
    public StructureDefinition? DefaultStructureDefinition { get; set; }

    private readonly Dictionary<Vector2I, PlacedStructure> _structureByOccupiedCell = new();

    private TileMapLayer? _groundLayer;
    private bool _isInitialized;

    /// <summary>
    /// Initializes the controller with the world's ground layer.
    /// </summary>
    /// <param name="groundLayer">The ground layer used to validate and position structures.</param>
    /// <returns>True when the controller is ready to place structures.</returns>
    public bool Initialize(TileMapLayer groundLayer)
    {
        if (DefaultStructureDefinition is null)
        {
            GD.PushError("StructurePlacementController requires a DefaultStructureDefinition resource.");
            return false;
        }

        _groundLayer = groundLayer;
        _isInitialized = true;
        return true;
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
        if (!_isInitialized || _groundLayer is null)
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

        // Configure the instance before AddChild triggers its scene-tree lifecycle.
        placedStructure.Initialize(definition, originCell);

        Vector2 worldPosition = GetFootprintCenterWorldPosition(originCell, definition.Footprint);
        placedStructure.Position = ToLocal(worldPosition);

        RegisterOccupiedCells(placedStructure);
        AddChild(placedStructure);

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
