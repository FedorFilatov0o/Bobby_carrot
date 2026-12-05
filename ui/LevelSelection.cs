using Godot;

public partial class LevelSelection : Control
{
    private GridContainer _levelsContainer;
    private Button _backButton;

    public override void _Ready()
    {
        _levelsContainer = GetNode<GridContainer>("CenterContainer/MenuContainer/LevelsContainer");
        _backButton = GetNode<Button>("CenterContainer/MenuContainer/BackButton");

        _backButton.Pressed += OnBackPressed;

        CreateLevelButtons();
    }

	private void CreateLevelButtons()
	{
		int levelNumber = 1;

		while (ResourceLoader.Exists($"res://levels/level_{levelNumber:D2}.tscn"))
		{
			Button button = new Button();

			button.Text = levelNumber.ToString();
			button.CustomMinimumSize = new Vector2(96, 64);
			button.Disabled = levelNumber > SaveManager.Instance.MaxUnlockedLevel;

			int selectedLevel = levelNumber;
			button.Pressed += void () => OnLevelPressed(selectedLevel);

			_levelsContainer.AddChild(button);

			levelNumber++;
		}
	}

    private void OnLevelPressed(int levelNumber)
    {
        SaveManager.Instance.SelectLevel(levelNumber);
        GetTree().ChangeSceneToFile("res://game/game.tscn");
    }

    private void OnBackPressed()
    {
        GetTree().ChangeSceneToFile("res://ui/main_menu.tscn");
    }
}