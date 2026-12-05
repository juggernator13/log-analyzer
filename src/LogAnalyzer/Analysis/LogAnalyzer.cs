using System.Diagnostics;

namespace LogAnalyzer;

public class LogAnalyzer
{
    private async Task<FileStats> ReadFileAsync(string path)
    {
        FileStats fileStats = new(path);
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

    public async Task<TotalStats> ReadFilesAsync(List<string> files)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();

        TotalStats totalStats = new();

        foreach (var file in files)
        {
            FileStats fileStats = await ReadFileAsync(file);
            totalStats.Add(fileStats);
        }

        stopwatch.Stop();

        totalStats.SetElapsed(stopwatch.Elapsed);

        return totalStats;
    }
}