namespace LogAnalyzer;

/// <summary>
/// Результат обработки файла.
/// </summary>
public enum FileStatus
{
    /// <summary>
    /// Файл прочитан до конца.
    /// </summary>
    Ok,

    /// <summary>
    /// Файл не удалось прочитать.
    /// </summary>
    Failed,

    /// <summary>
    /// Обработка прервана или не началась из-за отмены.
    /// </summary>
    Cancelled
}