using System.Collections.Generic;
using Godot;

public partial class Bobby : CharacterBody2D
{
    [Signal]
    public delegate void CellReachedEventHandler(Vector2 position);
    [Signal]
    public delegate void FadedEventHandler();
    [Signal]
    public delegate void DyingEventHandler();
    [Signal]
    public delegate void DiedEventHandler();

    [Export(PropertyHint.Range, "1,300,1")]
    public int Speed { get; set; } = 65;

    private const int TileSize = 32;

    private AnimatedSprite2D _animatedSprite;
    private readonly List<Vector2> _pressedDirections = new();
    private Level _level;
    private bool _isMoving = false;
    private bool _isFading = false;
    private bool _isDying = false;
    private Vector2 _startPosition;
    private Vector2 _targetPosition;
    private float _moveProgress;
    private double _totalMoveTime;
    private int _frameCount;
    private float _totalFrameDuration;
    private Timer _waitTimer;

    public override void _Ready()
    {
        _level = GetParent<Level>();
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

        _animatedSprite.Animation = "down";
        _animatedSprite.Frame = 0;

        _waitTimer = GetNode<Timer>("WaitTimer");
        _waitTimer.Start();
    }

    public override void _PhysicsProcess(double delta)
    {
        while (delta > 0 && !_isFading && (!_isDying || _isMoving))
        {
            if (!_isMoving)
            {
                Vector2 direction = GetDirection();

                if (direction == Vector2.Zero || TestMove(GlobalTransform, direction * TileSize))
                {
                    if (_level.ForcedDirection == Vector2.Zero && _waitTimer.IsStopped() && _animatedSprite.Animation != "wait")
                    {
                        _animatedSprite.Frame = 0;
                        _waitTimer.Start();
                    }

                    return;
                }

                StartMovement(direction);
            }

            delta = UpdateMovement(delta);
        }
    }

    public override void _Input(InputEvent inputEvent)
    {
        if (_isFading || _isDying) return;

        HandleDirection(inputEvent, "move_left", Vector2.Left);
        HandleDirection(inputEvent, "move_right", Vector2.Right);
        HandleDirection(inputEvent, "move_up", Vector2.Up);
        HandleDirection(inputEvent, "move_down", Vector2.Down);
    }

    private void StartMovement(Vector2 direction)
    {
        _waitTimer.Stop();
        _animatedSprite.Stop();

        _isMoving = true;
        _moveProgress = 0;

        _startPosition = Position;
        _targetPosition = Position + direction * TileSize;

        _totalMoveTime = (double)TileSize / Speed;

        _isDying = _level.IsCellFatal(GlobalPosition + direction * TileSize);

        if (_isDying || _level.ForcedDirection == Vector2.Zero) SetAnimation(direction);

        if (_isDying) EmitSignal(SignalName.Dying);
    }

    private double UpdateMovement(double delta)
    {
        double remainingTime = (1 - _moveProgress) * _totalMoveTime;
        double timeToUse = System.Math.Min(delta, remainingTime);

        _moveProgress += (float)(timeToUse / _totalMoveTime);
        _moveProgress = Mathf.Clamp(_moveProgress, 0, 1);

        Position = _startPosition.Lerp(_targetPosition, _moveProgress);

        bool isForcedMovement = _level.ForcedDirection != Vector2.Zero;

        if (_isDying || !isForcedMovement) UpdateAnimationFrame();

        if (delta >= remainingTime)
        {
            Position = _targetPosition;
            _isMoving = false;

            EmitSignal(SignalName.CellReached, GlobalPosition);

            if (_isDying) EmitSignal(SignalName.Died);
            else if (!isForcedMovement && _level.ForcedDirection != Vector2.Zero) _animatedSprite.Frame = 0;
        }

        return delta - timeToUse;
    }

    private void SetAnimation(Vector2 direction)
    {
        if (_isDying) _animatedSprite.Animation = "death";
        else if (direction == Vector2.Left) _animatedSprite.Animation = "left";
        else if (direction == Vector2.Right) _animatedSprite.Animation = "right";
        else if (direction == Vector2.Up) _animatedSprite.Animation = "up";
        else if (direction == Vector2.Down) _animatedSprite.Animation = "down";

        _frameCount = _animatedSprite.SpriteFrames.GetFrameCount(_animatedSprite.Animation);

        _totalFrameDuration = 0;

        for (int i = 0; i < _frameCount; i++)
        {
            _totalFrameDuration += _animatedSprite.SpriteFrames.GetFrameDuration(_animatedSprite.Animation, i);
        }

        _animatedSprite.Frame = 0;
    }

    private void UpdateAnimationFrame()
    {
        float animationProgress = _moveProgress * _totalFrameDuration;
        float accumulatedDuration = 0;

        for (int i = 0; i < _frameCount; i++)
        {
            accumulatedDuration += _animatedSprite.SpriteFrames.GetFrameDuration(_animatedSprite.Animation, i);

            if (animationProgress < accumulatedDuration)
            {
                _animatedSprite.Frame = i;
                return;
            }
        }

        _animatedSprite.Frame = _frameCount - 1;
    }

    private void HandleDirection(InputEvent inputEvent, string action, Vector2 direction)
    {
        if (inputEvent.IsActionPressed(action))
        {
            if (!_pressedDirections.Contains(direction))
            {
                _pressedDirections.Add(direction);
            }
        }
        else if (inputEvent.IsActionReleased(action))
        {
            _pressedDirections.Remove(direction);
        }
    }

    private Vector2 GetDirection()
    {
        if (_level.ForcedDirection != Vector2.Zero) return _level.ForcedDirection;

        return _pressedDirections.Count > 0 ? _pressedDirections[0] : Vector2.Zero;
    }

    private void OnWaitTimerTimeout()
    {
        _animatedSprite.Play("wait");
    }

    public async void Fade()
    {
        if (_isDying) return;

        _isFading = true;
        _waitTimer.Stop();
        _animatedSprite.Play("fade");

        await ToSignal(_animatedSprite, AnimatedSprite2D.SignalName.AnimationFinished);

        Hide();
        EmitSignal(SignalName.Faded);
    }
}