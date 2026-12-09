namespace LogAnalyzer;

public class LogEntry
{
    public DateTime Time { get; init; }
    public LogLevel Level { get; init; }
    public string Origin { get; init; } = "";
    public int? Duration { get; init; }
    public string Message { get; init; } = "";
}