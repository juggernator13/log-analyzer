namespace LogAnalyzer;

public class FileStats
{
    public string Path { get; private set; }

    public FileStatus Status { get; private set; }

    public long TotalLines { get; private set; }
    public long ParsedLines { get; private set; }
    public long BrokenLines { get; private set; }

    private readonly List<BrokenLine> _brokenSamples = new();
    private readonly Dictionary<LogLevel, long> _levelCounts = new();
    private readonly Dictionary<string, long> _errorsBySource = new();

    public IReadOnlyList<BrokenLine> BrokenSamples => _brokenSamples;
    public IReadOnlyDictionary<LogLevel, long> LevelCounts => _levelCounts;
    public IReadOnlyDictionary<string, long> ErrorsBySource => _errorsBySource;

    public void AddEntry(LogEntry entry)
    {
        TotalLines++;
        ParsedLines++;
        if (!_levelCounts.TryAdd(entry.Level, 1))
        {
            _levelCounts[entry.Level] += 1;
        }
        if (entry.Level == LogLevel.ERROR || entry.Level == LogLevel.FATAL)
        {
            if (!_errorsBySource.TryAdd(entry.Origin, 1))
            {
                _errorsBySource[entry.Origin] += 1;
            }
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
}