using System.Collections.Generic;
using Godot;

/// <summary>
/// Entry point for the citizen movement prototype.
/// </summary>
public partial class Main : Node2D
{
    private static readonly int _tileSize = 32;
    private static readonly int _groundColumns = 32;
    private static readonly int _groundRows = 18;

    private static readonly Color _groundColor = new(0.34f, 0.43f, 0.30f);
    private static readonly Color _gridLineColor = new(0.29f, 0.37f, 0.26f);

    private TileMapLayer _ground = null!;
    private Node2D _buildings = null!;
    private Line2D _cellHighlight = null!;
    private PackedScene? _buildingScene;
    private readonly HashSet<Vector2I> _occupiedCells = new();
    private Vector2I _hoveredCell;
    private bool _hasHoveredCell;

    /// <summary>
    /// Called when the main scene enters the scene tree.
    /// </summary>
    public override void _Ready()
    {
        _ground = GetNode<TileMapLayer>("Ground");
        _buildings = GetNode<Node2D>("Buildings");
        _cellHighlight = GetNode<Line2D>("CellHighlight");
        _cellHighlight.Visible = false;
        _buildingScene = GD.Load<PackedScene>("res://scenes/building.tscn");

        if (_buildingScene is null)
        {
            GD.PushError("Failed to load building scene.");
            return;
        }

        CreateGround();

        GD.Print("Orthogonal ground initialized.");
    }

    public override void _Process(double delta)
    {
        UpdateCellHighlight();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton mouseEvent ||
            mouseEvent.ButtonIndex != MouseButton.Left ||
            !mouseEvent.Pressed)
        {
            return;
        }

        UpdateCellHighlight();

        if (!_hasHoveredCell)
        {
            return;
        }

        PlaceBuilding(_hoveredCell);
    }

    private void CreateGround()
    {
        Image tileImage = Image.CreateEmpty(_tileSize, _tileSize, false, Image.Format.Rgba8);

        for (int y = 0; y < _tileSize; y++)
        {
            for (int x = 0; x < _tileSize; x++)
            {
                bool isGridLine = x == 0 || y == 0 || x == _tileSize - 1 || y == _tileSize - 1;
                Color color = isGridLine ? _gridLineColor : _groundColor;
                tileImage.SetPixel(x, y, color);
            }
        }

        ImageTexture tileTexture = ImageTexture.CreateFromImage(tileImage);

        TileSet tileSet = new()
        {
            TileSize = new Vector2I(_tileSize, _tileSize)
        };

        TileSetAtlasSource atlasSource = new()
        {
            Texture = tileTexture,
            TextureRegionSize = new Vector2I(_tileSize, _tileSize)
        };

        atlasSource.CreateTile(Vector2I.Zero);

        int sourceId = tileSet.AddSource(atlasSource);
        _ground.TileSet = tileSet;

        for (int row = 0; row < _groundRows; row++)
        {
            for (int column = 0; column < _groundColumns; column++)
            {
                Vector2I cell = new(column, row);
                _ground.SetCell(cell, sourceId, Vector2I.Zero);
            }
        }
    }

    private void UpdateCellHighlight()
    {
        Vector2 localMousePosition = _ground.ToLocal(GetGlobalMousePosition());
        Vector2I cell = _ground.LocalToMap(localMousePosition);

        _hasHoveredCell = _ground.GetCellSourceId(cell) != -1;
        _cellHighlight.Visible = _hasHoveredCell;

        if (!_hasHoveredCell)
        {
            return;
        }

        _hoveredCell = cell;
        _cellHighlight.GlobalPosition = _ground.ToGlobal(_ground.MapToLocal(cell));
    }

    private void PlaceBuilding(Vector2I cell)
    {
        if (_buildingScene is null)
        {
            return;
        }

        if (_occupiedCells.Contains(cell))
        {
            GD.Print($"Cannot build at cell: ({cell.X}, {cell.Y}). Cell is occupied.");
            return;
        }

        Node2D building = _buildingScene.Instantiate<Node2D>();
        _buildings.AddChild(building);
        building.GlobalPosition = _ground.ToGlobal(_ground.MapToLocal(cell));

        _occupiedCells.Add(cell);
        GD.Print($"Built at cell: ({cell.X}, {cell.Y})");
    }
}
