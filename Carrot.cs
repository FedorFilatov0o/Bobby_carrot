using Godot;

public partial class Carrot : Sprite2D
{
	[Signal]
	public delegate void CollectedEventHandler();
    [Export]
    public Texture2D CollectedTexture { get; set; }

    private Bobby _bobby;
    private bool _isCollected;

    public override void _Ready()
    {
        _bobby = (Bobby)GetTree().GetFirstNodeInGroup("player");
        _bobby.CellReached += OnCellReached;
    }

    private void OnCellReached(Vector2 position)
    {
        if (!_isCollected && GlobalPosition.IsEqualApprox(position))
        {
            _isCollected = true;
            Texture = CollectedTexture;

            EmitSignal(SignalName.Collected);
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