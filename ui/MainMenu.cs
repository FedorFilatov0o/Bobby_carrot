using Godot;

public partial class MainMenu : Control
{
    private Button _continueButton;
    private Button _newGameButton;
    private Button _levelsButton;
    private Button _exitButton;

    public override void _Ready()
    {
        _continueButton = GetNode<Button>("CenterContainer/MenuContainer/ContinueButton");
        _newGameButton = GetNode<Button>("CenterContainer/MenuContainer/NewGameButton");
        _levelsButton = GetNode<Button>("CenterContainer/MenuContainer/LevelsButton");
        _exitButton = GetNode<Button>("CenterContainer/MenuContainer/ExitButton");

        _continueButton.Pressed += OnContinuePressed;
        _newGameButton.Pressed += OnNewGamePressed;
        _levelsButton.Pressed += OnLevelsPressed;
        _exitButton.Pressed += OnExitPressed;

        _continueButton.Visible = SaveManager.Instance.HasActiveGame;
    }

    private void OnContinuePressed()
    {
        GetTree().ChangeSceneToFile("res://game/game.tscn");
    }

    private void OnNewGamePressed()
    {
        SaveManager.Instance.StartNewGame();
        GetTree().ChangeSceneToFile("res://game/game.tscn");
    }

    private void OnLevelsPressed()
    {
        GetTree().ChangeSceneToFile("res://ui/level_selection.tscn");
    }

    private void OnExitPressed()
    {
        GetTree().Quit();
    }
}