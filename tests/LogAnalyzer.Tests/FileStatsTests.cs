using System.Globalization;

namespace LogAnalyzer.Tests;

public class FileStatsTests
{
    [Fact]
    public void AddEntry_UnorderedTimes_SetsMinAndMax()
    {
        LogLineParser.TryParse("2026-11-01 12:00:00.670 | ERROR | CatalogService | 2814 | Email to user 69799 sent", out LogEntry? le1);
        LogLineParser.TryParse("2026-11-01 10:00:00.670 | ERROR | CatalogService | 2814 | Email to user 69799 sent", out LogEntry? le2);
        LogLineParser.TryParse("2026-11-01 14:00:00.670 | ERROR | CatalogService | 2814 | Email to user 69799 sent", out LogEntry? le3);
        
        var fileStats = new FileStats("path1");
        
        Assert.NotNull(le1);
        Assert.NotNull(le2);
        Assert.NotNull(le3);
        
        fileStats.AddEntry(le1);
        fileStats.AddEntry(le2);
        fileStats.AddEntry(le3);
        
        Assert.Equal("2026-11-01 10:00:00.670", fileStats.MinTime?.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
        Assert.Equal("2026-11-01 14:00:00.670", fileStats.MaxTime?.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void AddBroken_FiveLines_CountsAllKeepsThreeSamples()
    {
        FileStats fileStats = new FileStats("path1");
        
        fileStats.AddBroken(1, "text1");
        fileStats.AddBroken(2, "text2");
        fileStats.AddBroken(3, "text3");
        fileStats.AddBroken(4, "text4");
        fileStats.AddBroken(5, "text5");
        
        Assert.Equal(5, fileStats.BrokenLines);
        Assert.Equal(5, fileStats.TotalLines);
        Assert.Equal(3, fileStats.BrokenSamples.Count);
    }
}