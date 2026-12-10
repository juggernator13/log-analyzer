namespace LogAnalyzer.Tests;

public class LogAnalyzerTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("log-analyzer-tests-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private string CreateLogFile(string name, int errors, int infos, int broken)
    {
        var lines = new List<string>();
        for (int i = 0; i < errors; i++)
            lines.Add($"2026-11-01 01:00:00.000 | ERROR | OrderService | {i} | Order {i} failed");
        for (int i = 0; i < infos; i++)
            lines.Add($"2026-11-01 02:00:00.000 | INFO | OrderService | - | Order {i} created");
        for (int i = 0; i < broken; i++)
            lines.Add($"broken line {i}");

        string path = Path.Combine(_dir, name);
        File.WriteAllLines(path, lines);
        return path;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public async Task ReadFilesAsync_ParallelAndSequential_GiveSameTotals(int parallel)
    {
        const int fileCount = 5, errors = 100, infos = 200, broken = 10;
        List<string> files = Enumerable.Range(1, fileCount)
            .Select(i => CreateLogFile($"app{i}.log", errors, infos, broken))
            .ToList();

        LogAnalyzer analyzer = new LogAnalyzer();
        var totalStats = await analyzer.ReadFilesAsync(files, parallel, CancellationToken.None);

        Assert.All(totalStats.Files, f => Assert.Equal(FileStatus.Ok, f.Status));
        Assert.Equal(fileCount * (errors + infos + broken), totalStats.TotalLines);
        Assert.Equal(fileCount * broken, totalStats.BrokenLines);
        Assert.Equal(fileCount * errors, totalStats.LevelCounts[LogLevel.ERROR]);
        Assert.Equal(fileCount * infos, totalStats.LevelCounts[LogLevel.INFO]);
    }

    [Fact]
    public async Task ReadFilesAsync_MissingFile_MarkedFailedOthersCounted()
    {
        const int fileCount = 2, errors = 100, infos = 200, broken = 10;
        
        List<string> files = Enumerable.Range(1, fileCount)
            .Select(i => CreateLogFile($"app{i}.log", errors, infos, broken))
            .ToList();
        
        files.Insert(1, Path.Combine(_dir, "missing.log"));
        
        LogAnalyzer analyzer = new LogAnalyzer();
        var totalStats = await analyzer.ReadFilesAsync(files, 3, CancellationToken.None);
        
        Assert.Equal(FileStatus.Ok, totalStats.Files[0].Status);
        Assert.Equal(FileStatus.Ok, totalStats.Files[2].Status);
        Assert.Equal(FileStatus.Failed, totalStats.Files[1].Status);
        Assert.Equal("File not found",  totalStats.Files[1].Error);
        Assert.Equal(fileCount * (errors + infos + broken), totalStats.TotalLines);
        Assert.False(totalStats.IsIncomplete);
    }
}