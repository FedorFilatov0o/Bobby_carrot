using Godot;

public partial class Finish : AnimatedSprite2D
{
    [Signal]
    public delegate void ReachedEventHandler();

    private bool _isActive;
	private Bobby _bobby;

    public override void _Ready()
    {
		Animation = "active";
		Frame = 0;
		
		_bobby = (Bobby) GetTree().GetFirstNodeInGroup("player");
		_bobby.CellReached += OnCellReached;
    }

    public void Activate()
    {
        _isActive = true;
        Play("active");
    }

	private void OnCellReached(Vector2 position)
    {
        if (_isActive && GlobalPosition.IsEqualApprox(position))
        {
            _isActive = false;
            EmitSignal(SignalName.Reached);
        }
    }

    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(_bobby))
        {
            _bobby.CellReached -= OnCellReached;
        }
    }
}