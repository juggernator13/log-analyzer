namespace LogAnalyzer;

static class Program
{
    static readonly LogAnalyzer LogAnalyzer = new();

    static async Task LinesProcessed(LogAnalyzer analyzer, CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(1000, token);
                await Console.Error.WriteLineAsync($"Lines processed: {analyzer.LinesProcessed}");
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
    }
    
    static async Task<int> Main(string[] args)
    {
        if (!Options.TryParse(args, out Options? options, out string? error))
        {
            Console.Error.WriteLine($"Error: {error}");
            return 1;
        }
        
        using CancellationTokenSource cts = new();
        
        using CancellationTokenSource lineProcessedCts = new();

        ConsoleCancelEventHandler cancelEventHandler = (_, eventArgs) =>
        {
            if (cts.IsCancellationRequested)
            {
                return;
            }
            eventArgs.Cancel = true;
            cts.Cancel();
        };
        
        Console.CancelKeyPress += cancelEventHandler;

        try
        {
            var linesProcessed = LinesProcessed(LogAnalyzer, lineProcessedCts.Token);

            TotalStats stats = await LogAnalyzer.ReadFilesAsync(options.Files, options.Parallel, cts.Token);

            lineProcessedCts.Cancel();
            await linesProcessed;

            ConsoleReport.Write(stats, options.Top, Console.Out);
            if (options.OutPath != null)
            {
                await JsonReport.WriteAsync(stats, options.Top, options.OutPath);
            }

            if (stats.IsIncomplete)
            {
                return 130;
            }

            return stats.Files.Any(f => f.Status == FileStatus.Failed) ? 2 : 0;
        }
        catch (DirectoryNotFoundException)
        {
            Console.Error.WriteLine($"Output directory does not exist: {options.OutPath}");
            return 1;
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine($"Could not write report: {options.OutPath} ({ex.Message})");
            return 1;
        }
        catch (UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Access denied while writing report: {options.OutPath}");
            return 1;
        }
        finally
        {
            Console.CancelKeyPress -= cancelEventHandler;
        }
    }
}