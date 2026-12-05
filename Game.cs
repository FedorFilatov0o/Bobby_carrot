using Godot;

public partial class Game : Node2D
{
    private Node2D _levelContainer;
    private Level _level;
    private HUD _hud;
    private int _currentLevel;

    public override void _Ready()
    {
        _levelContainer = GetNode<Node2D>("LevelContainer");
        _hud = GetNode<HUD>("HUD");

		LoadLevel(1);
    }

	private void LoadLevel(int levelNumber)
    {
        string path = $"res://levels/level{levelNumber:D2}.tscn";
        PackedScene levelScene = GD.Load<PackedScene>(path);

        if (_level != null)
        {
            _level.CarrotCountChanged -= _hud.SetCarrotCount;
            _levelContainer.RemoveChild(_level);
            _level.QueueFree();
        }

        _currentLevel = levelNumber;

        _level = levelScene.Instantiate<Level>();
        _levelContainer.AddChild(_level);

        _level.CarrotCountChanged += _hud.SetCarrotCount;
        _hud.SetCarrotCount(_level.RemainingCarrots);
    }

    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(_level) && GodotObject.IsInstanceValid(_hud))
        {
            _level.CarrotCountChanged -= _hud.SetCarrotCount;
        }
    }
}