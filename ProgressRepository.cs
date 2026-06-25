using System.Text.Json;

namespace TypingTrainer;

public sealed class ProgressRepository
{
    private readonly string _filePath;

    public ProgressRepository()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TypingTrainer");

        Directory.CreateDirectory(directory);
        _filePath = Path.Combine(directory, "progress.json");
    }

    public TypingProgress Load()
    {
        if (!File.Exists(_filePath))
        {
            return new TypingProgress();
        }

        var json = File.ReadAllText(_filePath);
        var progress = JsonSerializer.Deserialize<TypingProgress>(json);
        return progress ?? new TypingProgress();
    }

    public void Save(TypingProgress progress)
    {
        var json = JsonSerializer.Serialize(progress, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_filePath, json);
    }
    
    public void Reset()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }
}
