public interface ICellObject
{
    bool IsFatal => false;

    void OnEnter() { }
    void OnExit() { }
}