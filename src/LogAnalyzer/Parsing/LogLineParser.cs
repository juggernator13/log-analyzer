using System.Globalization;
using System.Diagnostics.CodeAnalysis;

namespace LogAnalyzer;

public class LogLineParser
{
    public static bool TryParse(string line, [NotNullWhen(true)] out LogEntry? entry)
    {
        int? duration = null;
        entry = null;
        string[] parts = line.Split(" | ");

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
        if (!isLevel || !Enum.IsDefined(level))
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