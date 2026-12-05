using Godot;

public partial class HUD : CanvasLayer
{
    private const int MaxTime = 3599;

    private Label _carrotCount;
    private Label _time;
    private Timer _levelTimer;
    private int _elapsedSeconds;

    public override void _Ready()
    {
        _carrotCount = GetNode<Label>("CarrotCounter/Count");
        _time = GetNode<Label>("MenuContainer/Time");
        _levelTimer = GetNode<Timer>("LevelTimer");

        _levelTimer.Timeout += OnLevelTimerTimeout;
    }

    public void SetCarrotCount(int count)
    {
        _carrotCount.Text = count.ToString();
    }

    public void StartTimer()
    {
        _elapsedSeconds = 0;
        _time.Text = "00:00";
        _levelTimer.Paused = false;
        _levelTimer.Start();
    }

    public void StopTimer()
    {
        _levelTimer.Stop();
    }

    public void PauseTimer(bool paused)
    {
        _levelTimer.Paused = paused;
    }

    private void OnLevelTimerTimeout()
    {
        _elapsedSeconds++;

        _time.Text = $"{_elapsedSeconds / 60:D2}:{_elapsedSeconds % 60:D2}";

        if (_elapsedSeconds == MaxTime) _levelTimer.Stop();
    }
}