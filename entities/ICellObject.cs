using Godot;

public interface ICellObject
{
    bool IsFatal => false;
    Vector2 ForcedDirection => Vector2.Zero;

    void OnEnter() { }
    void OnExit() { }
}