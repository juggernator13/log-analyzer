namespace LogAnalyzer;

static class Program
{
    static readonly LogAnalyzer LogAnalyzer = new();

    static async Task<int> Main(string[] args)
    {
        if (!Options.TryParse(args, out Options? options, out string? error))
        {
            Console.Error.WriteLine($"Error: {error}");
            return 1;
        }
        
        CancellationTokenSource cts = new();
        
        TotalStats stats = await LogAnalyzer.ReadFilesAsync(options.Files, options.Parallel, cts.Token);
        
        ConsoleReport.Write(stats, options.Top, Console.Out);

        return stats.Files.Any(f => f.Status == FileStatus.Failed) ? 2 : 0;
    }
}