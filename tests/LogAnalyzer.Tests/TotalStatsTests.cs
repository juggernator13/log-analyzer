using System.Globalization;

namespace LogAnalyzer.Tests;

public class TotalStatsTests
{
    [Theory]
    [InlineData(true)]  
    [InlineData(false)] 
    public void Add_FileWithoutEntries_KeepsMinAndMaxTime(bool emptyFirst)
    {
        LogLineParser.TryParse("2026-11-01 10:00:00.670 | ERROR | CatalogService | 2814 | Email to user 69799 sent", out LogEntry? le1);
        LogLineParser.TryParse("2026-11-01 14:00:00.670 | ERROR | CatalogService | 2814 | Email to user 69799 sent", out LogEntry? le2);

        FileStats fileA = new FileStats("path1");
        FileStats fileB = new FileStats("path2");
        
        fileA.AddEntry(le1!);
        fileA.AddEntry(le2!);
        
        var totalStats = new TotalStats(); 

        if (emptyFirst)
        {
            totalStats.Add(fileB);
            totalStats.Add(fileA);
        }
        else
        {
            totalStats.Add(fileA);
            totalStats.Add(fileB);
        }
        
        Assert.Equal("2026-11-01 10:00:00.670", totalStats.MinTime?.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
        Assert.Equal("2026-11-01 14:00:00.670", totalStats.MaxTime?.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
    }
}