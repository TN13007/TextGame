using Godot;

/// <summary>
/// Represents a citizen that wanders around its initial position.
/// </summary>
public partial class Citizen : CharacterBody2D
{
    private static readonly float _movementSpeed = 24.0f;
    private static readonly float _wanderRadius = 36.0f;
    private static readonly float _arrivalDistance = 2.0f;
    private static readonly float _minimumWaitTime = 0.5f;
    private static readonly float _maximumWaitTime = 1.5f;

    private readonly RandomNumberGenerator _random = new();

    private AnimatedSprite2D _visual = null!;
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
        _visual = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        ConfigureVisual();

        _wanderCenter = GlobalPosition;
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

        if (GlobalPosition.DistanceSquaredTo(_targetPosition) <= _arrivalDistance * _arrivalDistance)
        {
            Velocity = Vector2.Zero;
            _visual.Stop();
            _waitTimeRemaining = _random.RandfRange(_minimumWaitTime, _maximumWaitTime);
            _isWaiting = true;
            return;
        }

        Vector2 direction = GlobalPosition.DirectionTo(_targetPosition);
        Velocity = direction * _movementSpeed;
        UpdateVisual(direction);
        MoveAndSlide();
    }

    private void ConfigureVisual()
    {
        Texture2D? spriteTexture = SpriteTexture;
        SpriteFrames? sourceFrames = _visual.SpriteFrames;

        if (spriteTexture is null || sourceFrames is null)
        {
            return;
        }

        SpriteFrames spriteFrames = (SpriteFrames)sourceFrames.Duplicate(true);

        foreach (string animationName in spriteFrames.GetAnimationNames())
        {
            int frameCount = spriteFrames.GetFrameCount(animationName);

            for (int frameIndex = 0; frameIndex < frameCount; frameIndex++)
            {
                if (spriteFrames.GetFrameTexture(animationName, frameIndex) is AtlasTexture atlasTexture)
                {
                    atlasTexture.Atlas = spriteTexture;
                }
            }
        }

        _visual.SpriteFrames = spriteFrames;
    }

    private void UpdateVisual(Vector2 direction)
    {
        bool isMovingHorizontally = Mathf.Abs(direction.X) >= Mathf.Abs(direction.Y);
        string animation = isMovingHorizontally ? "walk_right" : "walk_down";

        _visual.FlipH = isMovingHorizontally && direction.X < 0.0f;

        if (!_visual.IsPlaying() || _visual.Animation != animation)
        {
            _visual.Play(animation);
        }
    }

    private void ChooseRandomTarget()
    {
        float angle = _random.Randf() * Mathf.Tau;
        float distance = Mathf.Sqrt(_random.Randf()) * _wanderRadius;
        _targetPosition = _wanderCenter + Vector2.FromAngle(angle) * distance;
    }
}
