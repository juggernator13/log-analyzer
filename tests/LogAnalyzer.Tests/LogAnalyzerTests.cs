namespace LogAnalyzer.Tests;

public class LogAnalyzerTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public async Task ReadFilesAsync_ParallelAndSequential_GiveSameTotals(int parallel)
    {
        IReadOnlyList<string> files = 
        [
            new ("/home/asd/repos/log-analyzer/data/small/app1.log"),
            new ("/home/asd/repos/log-analyzer/data/small/app2.log"),
            new ("/home/asd/repos/log-analyzer/data/small/app3.log"),
            new ("/home/asd/repos/log-analyzer/data/small/app4.log"),
            new ("/home/asd/repos/log-analyzer/data/small/app5.log")
        ];
        
        Dictionary<LogLevel, long> levels = new()
        {
            [LogLevel.DEBUG] = 6296, 
            [LogLevel.TRACE] = 6191, 
            [LogLevel.ERROR] = 6184,
            [LogLevel.INFO] = 18481,
            [LogLevel.FATAL] = 6281,
            [LogLevel.WARN] = 6039
        };

        LogAnalyzer analyzer = new LogAnalyzer();
        var totalStats = await analyzer.ReadFilesAsync(files, parallel, CancellationToken.None);
        
        Assert.Equal(50000, totalStats.TotalLines);
        Assert.Equal(49472, totalStats.ParsedLines);
        Assert.Equal(528, totalStats.BrokenLines);
        Assert.Equal(levels, totalStats.LevelCounts);
    }

    [Fact]
    public async Task ReadFilesAsync_MissingFile_MarkedFailedOthersCounted()
    {
        IReadOnlyList<string> files =
        [
            new("/home/asd/repos/log-analyzer/data/small/app1.log"),
            new("missing.log"),
            new("/home/asd/repos/log-analyzer/data/small/app3.log"),
        ];
        
        Dictionary<LogLevel, long> levels = new()
        {
            [LogLevel.DEBUG] = 2505, 
            [LogLevel.TRACE] = 2434, 
            [LogLevel.ERROR] = 2504,
            [LogLevel.INFO] = 7385,
            [LogLevel.FATAL] = 2537,
            [LogLevel.WARN] = 2412
        };
        
        LogAnalyzer analyzer = new LogAnalyzer();
        var totalStats = await analyzer.ReadFilesAsync(files, 4, CancellationToken.None);
        
        Assert.NotNull(totalStats);
        Assert.Equal(20000, totalStats.TotalLines);
        Assert.Equal(19777, totalStats.ParsedLines);
        Assert.Equal(223, totalStats.BrokenLines);
        Assert.Equal(levels, totalStats.LevelCounts);
        Assert.False(totalStats.IsIncomplete);
        Assert.Equal(FileStatus.Failed, totalStats.Files[1].Status );
        Assert.Equal("File not found", totalStats.Files[1].Error);
    }
}