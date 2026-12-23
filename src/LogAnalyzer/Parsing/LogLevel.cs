namespace LogAnalyzer;

/// <summary>
/// Уровень записи лога.
/// </summary>
public enum LogLevel
{
    /// <summary>
    /// Отладочная информация.
    /// </summary>
    DEBUG,

    /// <summary>
    /// Подробная трассировка.
    /// </summary>
    TRACE,

    /// <summary>
    /// Ошибка. Попадает в топы ошибок.
    /// </summary>
    ERROR,

    /// <summary>
    /// Обычное событие.
    /// </summary>
    INFO,

    /// <summary>
    /// Критическая ошибка. Попадает в топы ошибок.
    /// </summary>
    FATAL,

    /// <summary>
    /// Предупреждение.
    /// </summary>
    WARN
}