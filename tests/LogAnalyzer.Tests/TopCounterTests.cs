namespace LogAnalyzer.Tests;

public class TopCounterTests
{
    [Fact]
    public void Merge_OverlappingKeys_SumsCounts()
    {
        TopCounter<string> a = new();
        a.Increment("x");
        a.Increment("x");
        a.Increment("y");
        TopCounter<string> b = new();
        b.Increment("x");
        b.Increment("x");
        b.Increment("x");
        b.Increment("z");
        a.Merge(b);

        IReadOnlyList<KeyValuePair<string, int>> top = a.GetTop(10);
        IReadOnlyList<KeyValuePair<string, int>> expected =
        [
            new("x", 5),
            new("y", 1),
            new("z", 1)
        ];
        
        Assert.Equal(expected, top);
    }

    [Fact]
    public void GetTop_EqualCounts_OrdersByKey()
    {
        TopCounter<string> topCounter = new();
        topCounter.Increment("c");
        topCounter.Increment("a");
        topCounter.Increment("b");

        IReadOnlyList<KeyValuePair<string, int>> top = topCounter.GetTop(2);
        IReadOnlyList<KeyValuePair<string, int>> expected = 
        [
            new("a", 1),
            new("b", 1)
        ];
        
        Assert.Equal(expected, top);
    }
}