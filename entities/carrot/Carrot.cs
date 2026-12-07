using Godot;

public partial class Carrot : Sprite2D, ICellObject
{
    [Signal]
    public delegate void CollectedEventHandler();

    [Export]
    public Texture2D CollectedTexture { get; set; }

    private bool _isCollected;

    public void OnEnter()
    {
        if (_isCollected) return;

        _isCollected = true;
        Texture = CollectedTexture;

        EmitSignal(SignalName.Collected);
    }
}