using System.Text.Json;

namespace BICEngine.core.systems;

public class GameSettings
{
    public float MusicVolume { get; set; }
    public float SoundVolume { get; set; }
    public Dictionary<string, int> Controls { get; set; } = [];

}

public static class SettingsManager
{

    private static readonly string _savePath = "settings.json";

    public static void Save(GameSettings settings)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(settings, options);
        File.WriteAllText(_savePath, json);
    }

    public static GameSettings Load()
    {
        if (!File.Exists(_savePath))
            return new GameSettings();

        string json = File.ReadAllText(_savePath);
        return JsonSerializer.Deserialize<GameSettings>(json) ?? new GameSettings();
    }

}
