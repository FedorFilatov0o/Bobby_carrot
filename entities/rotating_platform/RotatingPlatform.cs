using Godot;

public partial class RotatingPlatform : AnimatedSprite2D, ICellObject
{
    private StaticBody2D _staticBody;

    public override void _Ready()
    {
        _staticBody = GetNode<StaticBody2D>("StaticBody2D");

        GetNode<CollisionShape2D>("StaticBody2D/TopCollision").Disabled = false;
        GetNode<CollisionShape2D>("StaticBody2D/RightCollision").Disabled = true;
        GetNode<CollisionShape2D>("StaticBody2D/BottomCollision").Disabled = Animation != "straight";
        GetNode<CollisionShape2D>("StaticBody2D/LeftCollision").Disabled = Animation != "corner";

        _staticBody.RotationDegrees = Frame * 90;
    }

    public void OnExit()
    {
        Frame = (Frame + 1) % SpriteFrames.GetFrameCount(Animation);
        _staticBody.RotationDegrees += 90;
    }
}