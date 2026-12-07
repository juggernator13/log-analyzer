namespace LogAnalyzer;

public class FileStats(string path)
{
    public string Path { get; private set; } = path;

    public FileStatus Status { get; private set; } = FileStatus.Ok;

    public string? Error { get; private set; } 
    
    public long TotalLines { get; private set; }
    public long ParsedLines { get; private set; }
    public long BrokenLines { get; private set; }

    private readonly List<BrokenLine> _brokenSamples = new();
    private readonly Dictionary<LogLevel, long> _levelCounts = new();

    public IReadOnlyList<BrokenLine> BrokenSamples => _brokenSamples;
    public IReadOnlyDictionary<LogLevel, long> LevelCounts => _levelCounts;
    public TopCounter<string> ErrorsBySource { get; } = new();
    public TopCounter<string> ErrorTemplates { get; } = new();
    public Dictionary<string, DurationStats> DurationsBySource { get; } = new();

    public DateTime? MinTime { get; private set; }
    public DateTime? MaxTime { get; private set; }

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
            if (!DurationsBySource.TryGetValue(entry.Origin, out var stats))
            {
                stats = new DurationStats();
                DurationsBySource[entry.Origin] = stats;
            }

            stats.Add(entry.Duration.Value);
        }

        if (entry.Level == LogLevel.ERROR || entry.Level == LogLevel.FATAL)
        {
            ErrorsBySource.Increment(entry.Origin);
            ErrorTemplates.Increment(MessageTemaplate.PrepareMessage(entry.Message));
        }
    }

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
    
    public void MarkFailed(string error)
    {
        Status = FileStatus.Failed;
        Error = error;
    }
    
    public void MarkCancelled()
    {
        Status = FileStatus.Cancelled;
    }
}