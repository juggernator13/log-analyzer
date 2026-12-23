namespace LogAnalyzer;

/// <summary>
/// Статистика одного файла. Заполняется только той задачей, которая читает файл,
/// поэтому не требует блокировок.
/// </summary>
/// <param name="path">Путь к файлу.</param>
public class FileStats(string path)
{
    /// <summary>
    /// Путь к файлу в том виде, в каком он попадёт в отчёт.
    /// </summary>
    public string Path { get; private set; } = path;

    /// <summary>
    /// Результат обработки. До вызова <see cref="MarkFailed"/> или <see cref="MarkCancelled"/> равен <see cref="FileStatus.Ok"/>.
    /// </summary>
    public FileStatus Status { get; private set; } = FileStatus.Ok;

    /// <summary>
    /// Причина ошибки. Заполняется только при статусе <see cref="FileStatus.Failed"/>.
    /// </summary>
    public string? Error { get; private set; } 
    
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

    private readonly List<BrokenLine> _brokenSamples = new();
    private readonly Dictionary<LogLevel, long> _levelCounts = new();
    private readonly Dictionary<string, DurationStats> _durationsBySource = new();

    /// <summary>
    /// Первые битые строки файла, не более трёх.
    /// </summary>
    public IReadOnlyList<BrokenLine> BrokenSamples => _brokenSamples;

    /// <summary>
    /// Число записей по уровням. Уровни без записей отсутствуют.
    /// </summary>
    public IReadOnlyDictionary<LogLevel, long> LevelCounts => _levelCounts;

    /// <summary>
    /// Число записей ERROR и FATAL по источникам.
    /// </summary>
    public TopCounter<string> ErrorsBySource { get; } = new();

    /// <summary>
    /// Число записей ERROR и FATAL по шаблонам сообщений.
    /// </summary>
    public TopCounter<string> ErrorTemplates { get; } = new();

    /// <summary>
    /// Время выполнения по источникам. Записи без длительности не входят.
    /// </summary>
    public IReadOnlyDictionary<string, DurationStats> DurationsBySource =>  _durationsBySource;

    /// <summary>
    /// Время самой ранней записи или <see langword="null"/>, если записей нет.
    /// </summary>
    public DateTime? MinTime { get; private set; }

    /// <summary>
    /// Время самой поздней записи или <see langword="null"/>, если записей нет.
    /// </summary>
    public DateTime? MaxTime { get; private set; }

    /// <summary>
    /// Учитывает разобранную запись во всех счётчиках.
    /// </summary>
    /// <param name="entry">Запись лога.</param>
    public void AddEntry(LogEntry entry)
    {
        TotalLines++;
        ParsedLines++;

        if (!_levelCounts.TryAdd(entry.Level, 1))
        {
            _levelCounts[entry.Level] += 1;
        }

        if (MinTime == null || MinTime > entry.Time)
        {
            MinTime = entry.Time;
        }

        if (MaxTime == null || MaxTime < entry.Time)
        {
            MaxTime = entry.Time;
        }

        if (entry.Duration != null)
        {
            if (!_durationsBySource.TryGetValue(entry.Origin, out var stats))
            {
                stats = new DurationStats();
                _durationsBySource[entry.Origin] = stats;
            }

            stats.Add(entry.Duration.Value);
        }

        if (entry.Level == LogLevel.ERROR || entry.Level == LogLevel.FATAL)
        {
            ErrorsBySource.Increment(entry.Origin);
            ErrorTemplates.Increment(MessageTemplate.PrepareMessage(entry.Message));
        }
    }

    /// <summary>
    /// Учитывает битую строку. Первые три сохраняются как примеры.
    /// </summary>
    /// <param name="lineNumber">Номер строки в файле, начиная с 1.</param>
    /// <param name="text">Исходный текст строки.</param>
    public void AddBroken(int lineNumber, string text)
    {
        TotalLines++;
        BrokenLines++;
        if (_brokenSamples.Count < 3)
        {
            BrokenLine brokenLine = new(lineNumber, text);
            _brokenSamples.Add(brokenLine);
        }
    }
    
    /// <summary>
    /// Отмечает, что файл не удалось прочитать. Уже собранная статистика сохраняется.
    /// </summary>
    /// <param name="error">Причина ошибки для отчёта.</param>
    public void MarkFailed(string error)
    {
        Status = FileStatus.Failed;
        Error = error;
    }
    
    /// <summary>
    /// Отмечает, что обработка прервана до конца файла или не началась.
    /// </summary>
    public void MarkCancelled()
    {
        Status = FileStatus.Cancelled;
    }
}