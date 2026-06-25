namespace TypingTrainer;

public sealed class TypingProgress
{
    public int CompletedSentences { get; set; }
    public int TotalCharsTyped { get; set; }
    public int TotalErrors { get; set; }
    public double BestWpm { get; set; }
    public string CurrentSentence { get; set; } = string.Empty;
    public string CurrentInput { get; set; } = string.Empty;
}
