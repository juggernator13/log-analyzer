using System.Globalization;
using System.Diagnostics.CodeAnalysis;

namespace LogAnalyzer;

/// <summary>
/// Разбирает строки вида «время | уровень | источник | мс или - | сообщение».
/// </summary>
public static class LogLineParser
{
    /// <summary>
    /// Разбирает одну строку лога. Регистр букв в уровне не важен.
    /// </summary>
    /// <param name="line">Строка из файла.</param>
    /// <param name="entry">Запись или <see langword="null"/>, если строка битая.</param>
    /// <returns><see langword="true"/>, если строка соответствует формату.</returns>
    public static bool TryParse(string line, [NotNullWhen(true)] out LogEntry? entry)
    {
        int? duration = null;
        entry = null;
        string[] parts = line.Split(" | ", 5);

        if (parts.Length != 5)
        {
            return false;
        }

        bool isTime = DateTime.TryParseExact(parts[0], "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime time);
        if (!isTime)
        {
            return false;
        }

        bool isLevel = Enum.TryParse(parts[1], ignoreCase: true, out LogLevel level);
        if (!isLevel || !Enum.IsDefined(level) || !string.Equals(level.ToString(), parts[1], StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (parts[3] != "-")
        {
            bool isDuration = int.TryParse(parts[3], out int parsedDuration);
            if (isDuration && parsedDuration >= 0)
            {
                duration = parsedDuration;
            }
            else
            {
                return false;
            }
        }

        if (string.IsNullOrWhiteSpace(parts[2]))
        {
            return false;
        }

        entry = new()
        {
            Time = time,
            Level = level,
            Origin = parts[2],
            Duration = duration,
            Message = parts[4]
        };
        return true;
    }
}