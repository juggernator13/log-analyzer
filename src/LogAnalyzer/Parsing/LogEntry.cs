namespace LogAnalyzer;

public class LogEntry
{
    public DateTime Time { get; set; }
    public LogLevel Level { get; set; }
    public string Origin { get; set; } = "";
    public int? Duration;
    public string Message { get; set; } = "";
}
///2026-11-01 01:04:05.824 | INFO | PaymentService | 2427 | Payment for order 98 failed: timeout after 409 ms