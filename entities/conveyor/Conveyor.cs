using Godot;
using System;

public partial class Conveyor : AnimatedSprite2D, ICellObject
{
    public enum ConveyorDirection
    {
        Down,
        Left,
        Right,
        Up
    }

    [Export]
    public ConveyorDirection Direction { get; set; } = ConveyorDirection.Down;

    public Vector2 ForcedDirection
    {
        get
        {
            return Direction switch
            {
                ConveyorDirection.Down => Vector2.Down,
                ConveyorDirection.Left => Vector2.Left,
                ConveyorDirection.Right => Vector2.Right,
                ConveyorDirection.Up => Vector2.Up,
                _ => throw new ArgumentOutOfRangeException(nameof(Direction))
            };
        }
    }

    public override void _Ready()
    {
        StaticBody2D staticBody = GetNode<StaticBody2D>("StaticBody2D");

        staticBody.Rotation = ForcedDirection.Angle();

        Play(Direction.ToString().ToLowerInvariant());
    }
}