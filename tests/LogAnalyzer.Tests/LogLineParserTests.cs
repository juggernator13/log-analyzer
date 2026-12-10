using System.Globalization;

namespace LogAnalyzer.Tests;

public class LogLineParserTests
{
    [Theory]
    [InlineData("")]
    [InlineData("trash")]
    [InlineData("2026-11-01 01:00:00.023 | TRACE")] 
    [InlineData("2026-13-45 01:00:00.023 | TRACE | AuthService | 2488 | Order 91205 created")]
    [InlineData("2026-11-01 01:00:00.023 | FOO | AuthService | 2488 | Order 91205 created")]
    [InlineData("2026-11-01 01:00:00.023 | TRACE | AuthService | abc | Order 91205 created")]
    public void Parse_MalformedLine_ReturnsInvalid(string line)
    {
        var result = LogLineParser.TryParse(line, out LogEntry? logEntry);
        Assert.False(result);
        Assert.Null(logEntry);
    }

    [Theory]
    [InlineData("2026-11-01 01:00:00.670 | ERROR | CatalogService | 2814 | Email to user 69799 sent")]
    [InlineData("2026-11-01 01:00:00.670 | ERROR | CatalogService | - | Email to user 69799 sent")]
    [InlineData("2026-11-01 01:00:00.670 | ERROR | CatalogService | 2814 | ")]
    [InlineData("2026-11-01 01:00:00.670 | ERROR | CatalogService | 2814 | Email to user | 69799 sent | ")]
    public void Parse_ValidLine_ReturnsValid(string line)
    {
        var result = LogLineParser.TryParse(line, out LogEntry? logEntry);
        Assert.True(result);
        Assert.NotNull(logEntry);
    }

    [Fact]
    public void Parse_ValidLine_ReturnTrue()
    {
        LogLineParser.TryParse("2026-11-01 01:00:00.670 | ERROR | CatalogService | 2814 | Email to user 69799 sent", out LogEntry? logEntry);
        Assert.True(logEntry != null);
        Assert.Equal("2026-11-01 01:00:00.670", logEntry.Time.ToString("yyyy-MM-dd HH:mm:ss.fff",CultureInfo.InvariantCulture));
        Assert.Equal("ERROR", logEntry.Level.ToString(), StringComparer.OrdinalIgnoreCase);
        Assert.Equal("CatalogService", logEntry.Origin, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(2814, logEntry.Duration);
        Assert.Equal("Email to user 69799 sent", logEntry.Message, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_ValidLine_DurationIsNull()
    {
        LogLineParser.TryParse("2026-11-01 01:00:00.670 | ERROR | CatalogService | - | Email to user 69799 sent", out LogEntry? logEntry);
        Assert.True(logEntry != null);
        Assert.True(logEntry.Duration == null);
    }

    [Fact]
    public void Parse_ValidLine_PreservesFullMessage()
    {
        LogLineParser.TryParse("2026-11-01 01:00:00.670 | ERROR | CatalogService | - | Email to | user 697|99 sent | ", out LogEntry? logEntry);
        Assert.True(logEntry != null);
        Assert.Equal("Email to | user 697|99 sent | ", logEntry.Message, StringComparer.OrdinalIgnoreCase);
    }
}