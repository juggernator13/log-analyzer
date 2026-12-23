namespace LogAnalyzer;

/// <summary>
/// Общая статистика по всем файлам.
/// </summary>
public class TotalStats
{
    private readonly List<FileStats> _files = new();
    private readonly Dictionary<LogLevel, long> _levelCounts = new();
    private readonly Dictionary<string, DurationStats> _durationsBySource = new();
    
    /// <summary>
    /// Обработка прервана, данные неполные.
    /// </summary>
    public bool IsIncomplete { get; private set; }

    /// <summary>
    /// Статистика отдельных файлов в порядке добавления.
    /// </summary>
    public IReadOnlyList<FileStats> Files => _files;

    /// <summary>
    /// Всего прочитано строк, включая битые.
    /// </summary>
    public long TotalLines { get; private set; }

    /// <summary>
    /// Сколько строк соответствует формату лога.
    /// </summary>
    public long ParsedLines { get; private set; }

    /// <summary>
    /// Сколько строк не удалось разобрать.
    /// </summary>
    public long BrokenLines { get; private set; }

    /// <summary>
    /// Число записей по уровням. Уровни без записей отсутствуют.
    /// </summary>
    public IReadOnlyDictionary<LogLevel, long> LevelCounts => _levelCounts;

    /// <summary>
    /// Время самой ранней записи или <see langword="null"/>, если записей нет.
    /// </summary>
    public DateTime? MinTime { get; private set; }

    /// <summary>
    /// Время самой поздней записи или <see langword="null"/>, если записей нет.
    /// </summary>
    public DateTime? MaxTime { get; private set; }

    /// <summary>
    /// Время выполнения по источникам. Записи без длительности не входят.
    /// </summary>
    public IReadOnlyDictionary<string, DurationStats> DurationsBySource => _durationsBySource;

    /// <summary>
    /// Число записей ERROR и FATAL по источникам.
    /// </summary>
    public TopCounter<string> ErrorsBySource { get; } = new();

    /// <summary>
    /// Число записей ERROR и FATAL по шаблонам сообщений.
    /// </summary>
    public TopCounter<string> ErrorTemplates { get; } = new();

    /// <summary>
    /// Продолжительность анализа.
    /// </summary>
    public TimeSpan Elapsed { get; private set; }

    /// <summary>
    /// Добавляет файл в список и прибавляет его показатели к общим.
    /// </summary>
    /// <param name="file">Статистика файла, обработка которого закончена. Не изменяется.</param>
    public void Add(FileStats file)
    {
        _files.Add(file);

        TotalLines += file.TotalLines;
        ParsedLines += file.ParsedLines;
        BrokenLines += file.BrokenLines;

        foreach (var level in file.LevelCounts)
        {
            if (!_levelCounts.TryAdd(level.Key, level.Value))
            {
                _levelCounts[level.Key] += level.Value;
            }
        }

        if (file.MinTime != null && (MinTime == null || file.MinTime < MinTime))
        {
            MinTime = file.MinTime;
        }

        if (file.MaxTime != null && (MaxTime == null || file.MaxTime > MaxTime))
        {
            MaxTime = file.MaxTime;
        }

        foreach (var (source, otherStats) in file.DurationsBySource)
        {
            if (!_durationsBySource.TryGetValue(source, out var stats))
            {
                stats = new DurationStats();
                _durationsBySource[source] = stats;
            }

            stats.Merge(otherStats);
        }

        ErrorsBySource.Merge(file.ErrorsBySource);
        ErrorTemplates.Merge(file.ErrorTemplates);
    }

    /// <summary>
    /// Сохраняет продолжительность анализа.
    /// </summary>
    /// <param name="elapsed">Измеренное время.</param>
    public void SetElapsed(TimeSpan elapsed)
    {
        Elapsed = elapsed;
    }
    
    /// <summary>
    /// Отмечает, что обработка прервана и данные неполные.
    /// </summary>
    public void MarkIncomplete()
    {
        IsIncomplete = true;
    }
}