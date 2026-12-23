namespace LogAnalyzer;

/// <summary>
/// Разобранная строка лога.
/// </summary>
public class LogEntry
{
    /// <summary>
    /// Время записи с точностью до миллисекунд.
    /// </summary>
    public DateTime Time { get; init; }

    /// <summary>
    /// Уровень записи.
    /// </summary>
    public LogLevel Level { get; init; }

    /// <summary>
    /// Источник: сервис или модуль, который сделал запись.
    /// </summary>
    public string Origin { get; init; } = "";

    /// <summary>
    /// Время выполнения в миллисекундах или <see langword="null"/>, если в строке стоит «-».
    /// </summary>
    public int? Duration { get; init; }

    /// <summary>
    /// Текст сообщения. Может быть пустым и содержать разделитель « | ».
    /// </summary>
    public string Message { get; init; } = "";
}