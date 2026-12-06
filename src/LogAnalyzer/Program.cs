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
        TotalStats stats = await LogAnalyzer.ReadFilesAsync(options.Files);

        ConsoleReport.Write(stats, options.Top, Console.Out);

        return 0;
    }
}