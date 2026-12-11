using Godot;

/// <summary>
/// Represents a citizen that wanders around its initial position.
/// </summary>
public partial class Citizen : CharacterBody2D
{
    private const float MovementSpeed = 24.0f;
    private const float WanderRadius = 36.0f;
    private const float ArrivalDistance = 2.0f;
    private const float MinimumWaitTime = 0.5f;
    private const float MaximumWaitTime = 1.5f;

    private readonly RandomNumberGenerator _random = new();

    private Vector2 _wanderCenter;
    private Vector2 _targetPosition;
    private float _waitTimeRemaining;
    private bool _isWaiting;

    /// <summary>
    /// Gets or sets the texture used to display this citizen.
    /// </summary>
    [Export]
    public Texture2D? SpriteTexture { get; set; }

    public override void _Ready()
    {
        _random.Randomize();
        _wanderCenter = GlobalPosition;

        if (SpriteTexture is not null)
        {
            GetNode<Sprite2D>("Sprite2D").Texture = SpriteTexture;
        }

        ChooseRandomTarget();
    }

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

        Velocity = GlobalPosition.DirectionTo(_targetPosition) * MovementSpeed;
        MoveAndSlide();
    }

    private void ChooseRandomTarget()
    {
        float angle = _random.Randf() * Mathf.Tau;
        float distance = Mathf.Sqrt(_random.Randf()) * WanderRadius;
        _targetPosition = _wanderCenter + Vector2.FromAngle(angle) * distance;
    }
}
