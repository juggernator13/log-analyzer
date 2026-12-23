using System.Globalization;

namespace LogAnalyzer;

/// <summary>
/// Текстовый отчёт.
/// </summary>
public static class ConsoleReport
{
    /// <summary>
    /// Выводит отчёт. Если обработка прервана, в начале ставится пометка о неполных данных.
    /// </summary>
    /// <param name="stats">Общая статистика.</param>
    /// <param name="top">Сколько позиций выводить в топах.</param>
    /// <param name="output">Куда писать отчёт.</param>
    public static void Write(TotalStats stats, int top, TextWriter output)
    {
        if (stats.IsIncomplete)
        {
            output.WriteLine();
            output.WriteLine("INCOMPLETE REPORT: provided by user");
        }
        
        output.WriteLine("=== Files ===");
        
        foreach (var s in stats.Files)
        {
            if (s.Status == FileStatus.Ok || s.Status == FileStatus.Cancelled)
            {
                output.WriteLine(
                    $"{s.Path}  {s.Status}  lines {s.TotalLines}, parsed {s.ParsedLines}, malformed {s.BrokenLines}");
                foreach (var b in s.BrokenSamples)
                {
                    output.WriteLine($"line {b.LineNumber}: {b.Text}");
                }
            }
            else
            {
                output.WriteLine($"{s.Path}  {s.Status}  {s.Error}");
            }

            output.WriteLine("...");
        }

        output.WriteLine();

        output.WriteLine("=== Summary ===");
        output.WriteLine($"Lines {stats.TotalLines}, parsed {stats.ParsedLines}, malformed {stats.BrokenLines}");
        output.WriteLine($"Period: {stats.MinTime?.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)} " +
                         $"- {stats.MaxTime?.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)}");
        output.WriteLine($"Elapsed time: {stats.Elapsed}");

        output.WriteLine();

        output.WriteLine("=== Levels ===");
        foreach (var l in stats.LevelCounts)
        {
            output.WriteLine($"{l.Key} {l.Value}");
        }

        output.WriteLine();

        output.WriteLine($"=== Top {top} Error Sources ===");

        foreach (var (index, e) in stats.ErrorsBySource.GetTop(top).Index())
        {
            output.WriteLine($"{index + 1}. {e.Key} {e.Value}");
        }

        output.WriteLine();

        output.WriteLine("=== Duration by Source (ms) ===");

        foreach (var d in stats.DurationsBySource)
        {
            output.WriteLine($"{d.Key}  average {Math.Round(d.Value.Average, 1)}  max {d.Value.MaxDuration}");
        }
        
        output.WriteLine();

        output.WriteLine($"=== Top {top} Errors ===");

        foreach (var (index, e) in stats.ErrorTemplates.GetTop(top).Index())
        {
            output.WriteLine($"{index + 1}. {e.Key}  {e.Value}");
        }
    }
}