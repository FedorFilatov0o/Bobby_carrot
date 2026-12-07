using Godot;

public partial class HUD : CanvasLayer
{
    [Signal]
    public delegate void MenuPressedEventHandler();
    [Signal]
    public delegate void RestartPressedEventHandler();

    private const int MaxTime = 3599;

    private Label _carrotCount;
    private Label _time;
    private Timer _levelTimer;
    private TextureButton _menuButton;
    private TextureButton _restartButton;
    private int _elapsedSeconds;

    public override void _Ready()
    {
        _carrotCount = GetNode<Label>("CarrotCounter/Count");
        _time = GetNode<Label>("MenuContainer/Time");
        _levelTimer = GetNode<Timer>("LevelTimer");
        _menuButton = GetNode<TextureButton>("MenuContainer/MenuButton");
        _restartButton = GetNode<TextureButton>("MenuContainer/RestartButton");

        _levelTimer.Timeout += OnLevelTimerTimeout;
        _menuButton.Pressed += OnMenuButtonPressed;
        _restartButton.Pressed += OnRestartButtonPressed;
    }

    public void SetCarrotCount(int count)
    {
        _carrotCount.Text = count.ToString();
    }

    public void SetButtonsDisabled(bool disabled)
    {
        _menuButton.Disabled = disabled;
        _restartButton.Disabled = disabled;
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

    private void OnMenuButtonPressed()
    {
        EmitSignal(SignalName.MenuPressed);
    }

    private void OnRestartButtonPressed()
    {
        EmitSignal(SignalName.RestartPressed);
    }
}