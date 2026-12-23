using System.Text.Json;
using System.Text.Json.Serialization;

namespace LogAnalyzer;

/// <summary>
/// Отчёт в формате JSON.
/// </summary>
public static class JsonReport
{
    /// <summary>
    /// Сохраняет отчёт в файл. Существующий файл перезаписывается.
    /// </summary>
    /// <param name="stats">Общая статистика.</param>
    /// <param name="top">Сколько позиций сохранять в топах.</param>
    /// <param name="path">Путь к файлу отчёта. Папка должна существовать.</param>
    /// <returns>Задача, которая завершается после записи файла.</returns>
    /// <exception cref="DirectoryNotFoundException">Папка для отчёта не существует.</exception>
    /// <exception cref="UnauthorizedAccessException">Нет прав на запись или путь указывает на папку.</exception>
    /// <exception cref="IOException">Ошибка записи, например закончилось место на диске.</exception>
    public static async Task WriteAsync(TotalStats stats, int top, string path)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        };

        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, ToDto(stats, top), options);
    }

    private static ReportDto ToDto(TotalStats stats, int top) => new(
        stats.IsIncomplete,
        (long)stats.Elapsed.TotalMilliseconds,
        stats.Files.Select(ToDto).ToList(),
        new TotalsDto(
            stats.TotalLines,
            stats.ParsedLines,
            stats.BrokenLines,
            stats.MinTime,
            stats.MaxTime,
            stats.LevelCounts.ToDictionary(x => x.Key.ToString(), x => x.Value)
        ),
        stats.ErrorsBySource.GetTop(top)
            .Select(x => new TopItemDto(x.Key, x.Value)).ToList(),
        stats.DurationsBySource.Select(x => new DurationDto(
            x.Key,
            x.Value.Count > 0 ? x.Value.Average : null,
            x.Value.Count > 0 ? x.Value.MaxDuration : null
        )).ToList(),
        stats.ErrorTemplates.GetTop(top)
            .Select(x => new TopItemDto(x.Key, x.Value)).ToList()
    );

    private static FileDto ToDto(FileStats file) => new(
        file.Path,
        file.Status,
        file.Error,
        file.TotalLines,
        file.ParsedLines,
        file.BrokenLines,
        file.BrokenSamples.Select(x =>
            new BrokenLineDto(x.LineNumber, x.Text)).ToList()
    );

    private record ReportDto(
        bool Incomplete,
        long ElapsedMs,
        IReadOnlyList<FileDto> Files,
        TotalsDto Totals,
        IReadOnlyList<TopItemDto> TopErrorSources,
        IReadOnlyList<DurationDto> DurationsBySource,
        IReadOnlyList<TopItemDto> TopErrorTemplates);

    private record FileDto(
        string Path,
        FileStatus Status,
        string? Error,
        long TotalLines,
        long ParsedLines,
        long BrokenLines,
        IReadOnlyList<BrokenLineDto> BrokenSamples);

    private record BrokenLineDto(int LineNumber, string Text);

    private record TotalsDto(
        long TotalLines,
        long ParsedLines,
        long BrokenLines,
        DateTime? MinTime,
        DateTime? MaxTime,
        IReadOnlyDictionary<string, long> Levels);

    private record TopItemDto(string Key, long Count);

    private record DurationDto(string Source, double? AverageMs, long? MaxMs);
}
