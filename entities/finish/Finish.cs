using Godot;

public partial class Finish : AnimatedSprite2D, ICellObject
{
    [Signal]
    public delegate void ReachedEventHandler();

    private bool _isActive;

    public override void _Ready()
    {
        Animation = "active";
        Frame = 0;
    }

    public void Activate()
    {
        _isActive = true;
        Play("active");
    }

    public void OnEnter()
    {
        if (!_isActive) return;

        _isActive = false;

        EmitSignal(SignalName.Reached);
    }
}