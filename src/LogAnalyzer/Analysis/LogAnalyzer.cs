using System.Collections.Concurrent;
using System.Diagnostics;

namespace LogAnalyzer;

public class LogAnalyzer
{
    private long _linesProcessed;
    public long LinesProcessed { get => _linesProcessed; }
    
    private async Task<FileStats> ReadFileAsync(string path, CancellationToken cancellationToken)
    {
        FileStats fileStats = new(path);

        try
        {
            await foreach (var (index, line) in File.ReadLinesAsync(path, cancellationToken).Index()
                               .WithCancellation(cancellationToken))
            {
                if (LogLineParser.TryParse(line, out LogEntry? entry))
                {
                    fileStats.AddEntry(entry);
                }
                else
                {
                    fileStats.AddBroken(index + 1, line);
                }

                Interlocked.Increment(ref _linesProcessed);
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
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            fileStats.MarkCancelled();
        }

        return fileStats;
    }

    public async Task<TotalStats> ReadFilesAsync(IReadOnlyList<string> files, int parallel, CancellationToken cancellationToken)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();

        TotalStats totalStats = new();
        
        ParallelOptions options = new() 
            { 
                MaxDegreeOfParallelism = parallel, 
                CancellationToken = cancellationToken 
            };
        
        FileStats[] results = new FileStats[files.Count];
        try
        {
            await Parallel.ForEachAsync(files.Index(), options, async (entry, token) =>
            {
                var (index, file) = entry;
                FileStats fileStats = await ReadFileAsync(file, token);
                results[index] = fileStats;
            });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            totalStats.MarkIncomplete();
        }

        if (cancellationToken.IsCancellationRequested)
        {
            foreach (var (index, file) in files.Index())
            {
                FileStats fileStats = new(file);
                if (results.All(r => r.Path != fileStats.Path))
                {
                    fileStats.MarkCancelled();
                    results[index] = fileStats;
                }
            }
        }
        
        foreach (FileStats fileStats in results)
        {
            totalStats.Add(fileStats);
        }
        
        stopwatch.Stop();

        totalStats.SetElapsed(stopwatch.Elapsed);
        
        return totalStats;
    }
}