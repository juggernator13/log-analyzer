using System.Collections.Concurrent;
using System.Diagnostics;

namespace LogAnalyzer;

/// <summary>
/// Параллельно читает лог-файлы и собирает по ним статистику.
/// </summary>
public class LogAnalyzer
{
    private long _linesProcessed;

    /// <summary>
    /// Сколько строк прочитано на данный момент во всех файлах. Нужно для вывода прогресса.
    /// </summary>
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

    /// <summary>
    /// Обрабатывает файлы и объединяет результаты в порядке списка.
    /// Ошибка чтения или отмена не вызывает исключения, а отражается в статусе файла.
    /// </summary>
    /// <param name="files">Пути к файлам.</param>
    /// <param name="parallel">Сколько файлов обрабатывать одновременно. Значение -1 снимает ограничение.</param>
    /// <param name="cancellationToken">Токен отмены. После отмены возвращается частичный результат.</param>
    /// <returns>Общая статистика. При отмене <see cref="TotalStats.IsIncomplete"/> равно <see langword="true"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="parallel"/> равен 0 или меньше -1.</exception>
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
        
        FileStats?[] results = new FileStats[files.Count];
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
        }

        if (cancellationToken.IsCancellationRequested)
        {
            totalStats.MarkIncomplete();
            foreach (var (index, file) in files.Index())
            {
                if (results[index] == null)
                {
                    FileStats fileStats = new(file);
                    fileStats.MarkCancelled();
                    results[index] = fileStats;
                }
            }
        }
        
        foreach (FileStats? fileStats in results)
        {
            totalStats.Add(fileStats!);
        }
        
        stopwatch.Stop();

        totalStats.SetElapsed(stopwatch.Elapsed);
        
        return totalStats;
    }
}