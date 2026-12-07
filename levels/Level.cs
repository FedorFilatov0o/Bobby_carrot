using Godot;

public partial class Level : Node2D
{
    [Signal]
    public delegate void CarrotCountChangedEventHandler(int count);
    [Signal]
    public delegate void FinishReachedEventHandler();
    [Signal]
    public delegate void CompletedEventHandler();
    [Signal]
    public delegate void DeathStartedEventHandler();
    [Signal]
    public delegate void FailedEventHandler();

    public int RemainingCarrots { get; private set; }

    private Finish _finish;
    private Bobby _bobby;
    private LevelGrid _grid;
    private Vector2I _previousCell;

    public override void _Ready()
    {
        TileMapLayer tileMap = GetNode<TileMapLayer>("Map");
        Node2D carrots = GetNode<Node2D>("Objects/Carrots");
        Node2D spikes = GetNodeOrNull<Node2D>("Objects/Spikes");

        _finish = GetNode<Finish>("Objects/Finish");
        _bobby = GetNode<Bobby>("Bobby");

        _grid = new LevelGrid(tileMap);
        _previousCell = _grid.GetCell(_bobby.GlobalPosition);

        _finish.Reached += OnFinishReached;
        _bobby.Faded += OnBobbyFaded;
        _bobby.CellReached += OnCellReached;
        _bobby.Dying += OnBobbyDying;
        _bobby.Died += OnBobbyDied;

        foreach (Node child in carrots.GetChildren())
        {
            if (child is Carrot carrot)
            {
                RemainingCarrots++;
                carrot.Collected += OnCarrotCollected;
                _grid.RegisterObject(carrot);
            }
        }

        if (spikes != null)
        {
            foreach (Node child in spikes.GetChildren())
            {
                if (child is Spikes spike) _grid.RegisterObject(spike);
            }
        }

        _grid.RegisterObject(_finish);
    }

    public bool IsCellFatal(Vector2 position)
    {
        Vector2I cell = _grid.GetCell(position);

        return _grid.GetObject(cell)?.IsFatal ?? false;
    }

    private void OnCellReached(Vector2 position)
    {
        Vector2I currentCell = _grid.GetCell(position);

        _grid.GetObject(_previousCell)?.OnExit();
        _grid.GetObject(currentCell)?.OnEnter();

        _previousCell = currentCell;
    }

    private void OnCarrotCollected()
    {
        RemainingCarrots--;

        EmitSignal(SignalName.CarrotCountChanged, RemainingCarrots);

        if (RemainingCarrots == 0) _finish.Activate();
    }

    private void OnFinishReached()
    {
        EmitSignal(SignalName.FinishReached);
        _bobby.Fade();
    }

    private void OnBobbyFaded()
    {
        GD.Print("Level completed");

        EmitSignal(SignalName.Completed);
    }

    private void OnBobbyDying()
    {
        EmitSignal(SignalName.DeathStarted);
    }

    private void OnBobbyDied()
    {
        EmitSignal(SignalName.Failed);
    }
}