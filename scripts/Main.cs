using Godot;

/// <summary>
/// Entry point for the citizen movement prototype.
/// </summary>
public partial class Main : Node2D
{
    private const int TileSize = 32;
    private const int GroundColumns = 32;
    private const int GroundRows = 18;

    private static readonly Color _groundColor = new(0.34f, 0.43f, 0.30f);
    private static readonly Color _gridLineColor = new(0.29f, 0.37f, 0.26f);

    private TileMapLayer _ground = null!;

    /// <summary>
    /// Called when the main scene enters the scene tree.
    /// </summary>
    public override void _Ready()
    {
        _ground = GetNode<TileMapLayer>("Ground");
        CreateGround();

        GD.Print("Orthogonal ground initialized.");
    }

    private void CreateGround()
    {
        Image tileImage = Image.CreateEmpty(TileSize, TileSize, false, Image.Format.Rgba8);

        for (int y = 0; y < TileSize; y++)
        {
            for (int x = 0; x < TileSize; x++)
            {
                bool isGridLine = x == 0 || y == 0 || x == TileSize - 1 || y == TileSize - 1;
                Color color = isGridLine ? _gridLineColor : _groundColor;
                tileImage.SetPixel(x, y, color);
            }
        }

        ImageTexture tileTexture = ImageTexture.CreateFromImage(tileImage);

        TileSet tileSet = new()
        {
            TileSize = new Vector2I(TileSize, TileSize)
        };

        TileSetAtlasSource atlasSource = new()
        {
            Texture = tileTexture,
            TextureRegionSize = new Vector2I(TileSize, TileSize)
        };

        atlasSource.CreateTile(Vector2I.Zero);

        int sourceId = tileSet.AddSource(atlasSource);
        _ground.TileSet = tileSet;

        for (int row = 0; row < GroundRows; row++)
        {
            for (int column = 0; column < GroundColumns; column++)
            {
                Vector2I cell = new(column, row);
                _ground.SetCell(cell, sourceId, Vector2I.Zero);
            }
        }
    }
}
