namespace LogAnalyzer;

public class LogEntry
{
    public DateTime Time { get; set; }
    public LogLevel Level { get; set; }
    public string Origin { get; set; } = "";
    public int? Duration;
    public string Message { get; set; } = "";
}
