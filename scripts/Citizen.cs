using Godot;

/// <summary>
/// Represents a citizen that wanders around its initial position.
/// </summary>
public partial class Citizen : CharacterBody2D
{
    private const float ArrivalDistance = 2.0f;

    private readonly RandomNumberGenerator _random = new();

    private Vector2 _wanderCenter;
    private Vector2 _targetPosition;
    private float _waitTimeRemaining;
    private bool _isWaiting;

    /// <summary>
    /// Gets or sets the sprite texture used to display this citizen.
    /// </summary>
    [Export]
    public Texture2D? SpriteTexture { get; set; }

    /// <summary>
    /// Gets or sets the movement speed in pixels per second.
    /// </summary>
    [Export]
    public float MovementSpeed { get; set; } = 24.0f;

    /// <summary>
    /// Gets or sets the maximum distance from the initial position.
    /// </summary>
    [Export]
    public float WanderRadius { get; set; } = 36.0f;

    /// <summary>
    /// Gets or sets the minimum time to wait after reaching a destination.
    /// </summary>
    [Export]
    public float MinimumWaitTime { get; set; } = 0.5f;

    /// <summary>
    /// Gets or sets the maximum time to wait after reaching a destination.
    /// </summary>
    [Export]
    public float MaximumWaitTime { get; set; } = 1.5f;

    /// <summary>
    /// Initializes the citizen's visual and wandering area.
    /// </summary>
    public override void _Ready()
    {
        _random.Randomize();
        _wanderCenter = GlobalPosition;

        Sprite2D sprite = GetNode<Sprite2D>("Sprite2D");
        if (SpriteTexture is not null)
        {
            sprite.Texture = SpriteTexture;
        }

        ChooseRandomTarget();
    }

    /// <summary>
    /// Updates wandering during the physics lifecycle.
    /// </summary>
    /// <param name="delta">Time elapsed since the previous physics frame.</param>
    public override void _PhysicsProcess(double delta)
    {
        Wander((float)delta);
    }

    private void Wander(float delta)
    {
        if (_isWaiting)
        {
            _waitTimeRemaining -= delta;
            if (_waitTimeRemaining <= 0.0f)
            {
                _isWaiting = false;
                ChooseRandomTarget();
            }

            return;
        }

        if (GlobalPosition.DistanceSquaredTo(_targetPosition) <= ArrivalDistance * ArrivalDistance)
        {
            Velocity = Vector2.Zero;
            _waitTimeRemaining = _random.RandfRange(MinimumWaitTime, MaximumWaitTime);
            _isWaiting = true;
            return;
        }

        Vector2 direction = GlobalPosition.DirectionTo(_targetPosition);
        Velocity = direction * MovementSpeed;
        MoveAndSlide();
    }

    private void ChooseRandomTarget()
    {
        float angle = _random.Randf() * Mathf.Tau;
        float distance = Mathf.Sqrt(_random.Randf()) * WanderRadius;
        _targetPosition = _wanderCenter + Vector2.FromAngle(angle) * distance;
    }
}
