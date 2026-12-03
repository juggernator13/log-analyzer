namespace LogAnalyzer;

public class LogAnalyzer
{
    public async Task<FileStats> Read(string path)
    {
        FileStats fileStats = new();
        await foreach (var (index, line) in File.ReadLinesAsync(path).Index())
        {
            if (LogLineParser.TryParse(line, out LogEntry? entry))
            {
                fileStats.AddEntry(entry);
            }
            else
            {
                fileStats.AddBroken(index + 1, line);
            }
        }
        return fileStats;
    }
}