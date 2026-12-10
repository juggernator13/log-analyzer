namespace LogAnalyzer.Tests;

public class DurationStatsTests
{
    [Fact]
    public void Average_NoValues_ReturnsZero()
    {
        DurationStats stats = new();
        Assert.Equal(0, stats.Average);
    }

    [Fact]
    public void Merge_IntoEmpty_TakesOtherMax()
    {
        DurationStats a = new();
        DurationStats b = new();
        b.Add(30);
        b.Add(50);
        
        a.Merge(b);
        
        Assert.Equal(50, a.MaxDuration);
        Assert.Equal(2, a.Count);
        Assert.Equal(80, a.TotalDuration);
    }

    [Fact]
    public void Merge_EmptyIntoFilled_KeepsOwnMax()
    {
        DurationStats a = new();
        a.Add(50);
        DurationStats b = new();
        
        a.Merge(b);
        
        Assert.Equal(50, a.MaxDuration);
        Assert.Equal(1, a.Count);
    }
}