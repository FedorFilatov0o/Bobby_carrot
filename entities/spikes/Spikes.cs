using Godot;

public partial class Spikes : Sprite2D, ICellObject
{
    [Export]
    public Texture2D ActiveTexture { get; set; }

    public bool IsActive { get; private set; } = false;

    public bool IsFatal => IsActive;

    public void OnExit()
    {
        if (IsActive) return;

        IsActive = true;
        Texture = ActiveTexture;
    }
}