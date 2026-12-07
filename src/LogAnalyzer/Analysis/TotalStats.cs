namespace LogAnalyzer;

public class TotalStats
{
    private readonly List<FileStats> _files = new();
    private readonly Dictionary<LogLevel, long> _levelCounts = new();
    private readonly Dictionary<string, DurationStats> _durationsBySource = new();
    
    public bool IsIncomplete { get; private set; }

    public IReadOnlyList<FileStats> Files => _files;

    public long TotalLines { get; private set; }
    public long ParsedLines { get; private set; }
    public long BrokenLines { get; private set; }

    public IReadOnlyDictionary<LogLevel, long> LevelCounts => _levelCounts;

    public DateTime? MinTime { get; private set; }
    public DateTime? MaxTime { get; private set; }

    public IReadOnlyDictionary<string, DurationStats> DurationsBySource => _durationsBySource;

    public TopCounter<string> ErrorsBySource { get; } = new();
    public TopCounter<string> ErrorTemplates { get; } = new();

    public TimeSpan Elapsed { get; private set; }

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

    public void SetElapsed(TimeSpan elapsed)
    {
        Elapsed = elapsed;
    }
    
    public void MarkIncomplete()
    {
        IsIncomplete = true;
    }
}