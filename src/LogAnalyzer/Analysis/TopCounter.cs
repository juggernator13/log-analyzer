namespace LogAnalyzer;

public class TopCounter<TKey> where TKey : notnull
{
    private readonly Dictionary<TKey, int> _counts = new();

    public void Increment(TKey key)
    {
        if (!_counts.TryAdd(key, 1))
        {
            _counts[key] += 1;
        }
    }

    public void Merge(TopCounter<TKey> other)
    {
        foreach (var item in other._counts)
        {
            if (!_counts.TryAdd(item.Key, item.Value))
            {
                _counts[item.Key] += item.Value;
            }
        }
    }

    public IReadOnlyList<KeyValuePair<TKey, int>> GetTop(int n)
    {
        var results = _counts
            .OrderByDescending(c => c.Value)
            .ThenBy(c => c.Key)
            .Take(n).ToList();
        return results;
    }
}