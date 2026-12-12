using Godot;

/// <summary>
/// Composes the world scene and forwards player input to its feature controllers.
/// </summary>
public partial class Main : Node2D
{
    private static readonly int _tileSize = 32;
    private static readonly int _groundColumns = 32;
    private static readonly int _groundRows = 18;

    private static readonly Color _groundColor = new(0.34f, 0.43f, 0.30f);
    private static readonly Color _gridLineColor = new(0.29f, 0.37f, 0.26f);

    /// <summary>
    /// Gets or sets the scene path to the ground layer.
    /// </summary>
    [Export]
    public NodePath GroundLayerPath { get; set; } = new("Ground");

    /// <summary>
    /// Gets or sets the scene path to the hover highlight node.
    /// </summary>
    [Export]
    public NodePath CellHighlightPath { get; set; } = new("CellHighlight");

    /// <summary>
    /// Gets or sets the scene path to the structure placement controller.
    /// </summary>
    [Export]
    public NodePath StructurePlacementControllerPath { get; set; } = new("StructurePlacementController");

    private TileMapLayer _ground = null!;
    private Line2D _cellHighlight = null!;
    private StructurePlacementController _structurePlacementController = null!;
    private bool _isInitialized;
    private Vector2I _hoveredCell;
    private bool _hasHoveredCell;

    /// <summary>
    /// Called when the main scene enters the scene tree.
    /// </summary>
    public override void _Ready()
    {
        if (GroundLayerPath.IsEmpty() ||
            CellHighlightPath.IsEmpty() ||
            StructurePlacementControllerPath.IsEmpty())
        {
            GD.PushError("Main requires non-empty GroundLayerPath, CellHighlightPath and StructurePlacementControllerPath values.");
            return;
        }

        TileMapLayer? ground = GetNodeOrNull<TileMapLayer>(GroundLayerPath);
        Line2D? cellHighlight = GetNodeOrNull<Line2D>(CellHighlightPath);
        StructurePlacementController? structurePlacementController =
            GetNodeOrNull<StructurePlacementController>(StructurePlacementControllerPath);

        if (ground is null || cellHighlight is null || structurePlacementController is null)
        {
            GD.PushError("Main could not resolve one or more exported scene node paths. Check the Main scene Inspector values.");
            return;
        }

        _ground = ground;
        _cellHighlight = cellHighlight;
        _structurePlacementController = structurePlacementController;
        _cellHighlight.Visible = false;
        _isInitialized = true;

        CreateGround();

        GD.Print("Orthogonal ground initialized.");
    }

    public override void _Process(double delta)
    {
        if (!_isInitialized)
        {
            return;
        }

        UpdateCellHighlight();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_isInitialized)
        {
            return;
        }

        if (@event is not InputEventMouseButton mouseEvent ||
            !mouseEvent.Pressed ||
            (mouseEvent.ButtonIndex != MouseButton.Left &&
            mouseEvent.ButtonIndex != MouseButton.Right))
        {
            return;
        }

        UpdateCellHighlight();

        if (!_hasHoveredCell)
        {
            return;
        }

        if (mouseEvent.ButtonIndex == MouseButton.Left)
        {
            _structurePlacementController.TryPlaceStructure(_hoveredCell);
        }
        else
        {
            _structurePlacementController.TryRemoveStructure(_hoveredCell);
        }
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
}
