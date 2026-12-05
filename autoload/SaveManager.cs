using Godot;

public partial class SaveManager : Node
{
    private const string SavePath = "user://save.cfg";
    public static SaveManager Instance { get; private set; }
    public bool HasActiveGame { get; private set; } = false;
    public int CurrentLevel { get; private set; } = 1;
    public int MaxUnlockedLevel { get; private set; } = 1;

    public override void _Ready()
    {
        Instance = this;
        Load();
    }

    private void Load()
    {
        if (!FileAccess.FileExists(SavePath)) return;

        ConfigFile config = new ConfigFile();
        Error error = config.Load(SavePath);

        if (error != Error.Ok)
        {
            GD.PushError($"Ошибка загрузки сохранения: {error}");
            return;
        }

        HasActiveGame = config.GetValue("progress", "has_active_game", false).AsBool();
        CurrentLevel = config.GetValue("progress", "current_level", 1).AsInt32();
        MaxUnlockedLevel = config.GetValue("progress", "max_unlocked_level", 1).AsInt32();
    }

    private void Save()
    {
        ConfigFile config = new ConfigFile();

        config.SetValue("progress", "has_active_game", HasActiveGame);
        config.SetValue("progress", "current_level", CurrentLevel);
        config.SetValue("progress", "max_unlocked_level", MaxUnlockedLevel);

        Error error = config.Save(SavePath);

        if (error != Error.Ok) GD.PushError($"Ошибка записи сохранения: {error}");
    }

    public void StartNewGame()
    {
        HasActiveGame = true;
        CurrentLevel = 1;
        MaxUnlockedLevel = 1;
        
        Save();
    }

    public void CompleteLevel()
    {
        CurrentLevel++;
        MaxUnlockedLevel = Mathf.Max(MaxUnlockedLevel, CurrentLevel);

        Save();
    }

    public void CompleteGame()
    {
        HasActiveGame = false;
        Save();
    }

    public void SelectLevel(int levelNumber)
    {
        HasActiveGame = true;
        CurrentLevel = levelNumber;

        Save();
    }
}