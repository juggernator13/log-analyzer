using System.Collections.Concurrent;
using System.Diagnostics;

namespace LogAnalyzer;

public class LogAnalyzer
{
    private async Task<FileStats> ReadFileAsync(
        string path,
        CancellationToken cancellationToken)
    {
        FileStats fileStats = new(path);

        try
        {
            await foreach (var (index, line) in File.ReadLinesAsync(path, cancellationToken).Index())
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
        }
        catch (FileNotFoundException)
        {
            fileStats.MarkFailed("File not found");
        }
        catch (DirectoryNotFoundException)
        {
            fileStats.MarkFailed("Directory not found");
        }
        catch (UnauthorizedAccessException)
        {
            fileStats.MarkFailed("Access denied");
        }
        catch (IOException)
        {
            fileStats.MarkFailed("Read error");
        }

        return fileStats;
    }

    public async Task<TotalStats> ReadFilesAsync(List<string> files, int parallel, CancellationToken cancellationToken)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();

        TotalStats totalStats = new();
        
        ParallelOptions options = new() 
            { 
                MaxDegreeOfParallelism = parallel, 
                CancellationToken = cancellationToken 
            };
        
        ConcurrentBag<FileStats> results = new();
        
        await Parallel.ForEachAsync(files, options, async (file, token) =>
        {
            FileStats fileStats = await ReadFileAsync(file, token);
            results.Add(fileStats);
        });

        foreach (FileStats fileStats in results)
        {
            totalStats.Add(fileStats);
        }

        stopwatch.Stop();

        totalStats.SetElapsed(stopwatch.Elapsed);

        return totalStats;
    }
}