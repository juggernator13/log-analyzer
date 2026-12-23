namespace LogAnalyzer;

/// <summary>
/// Считает повторения ключей и выдаёт самые частые.
/// </summary>
/// <typeparam name="TKey">Тип ключа.</typeparam>
public class TopCounter<TKey> where TKey : notnull
{
    private readonly Dictionary<TKey, int> _counts = new();

    /// <summary>
    /// Увеличивает счётчик ключа на 1.
    /// </summary>
    /// <param name="key">Ключ. Если его ещё нет, счёт начинается с 1.</param>
    public void Increment(TKey key)
    {
        if (!_counts.TryAdd(key, 1))
        {
            _counts[key] += 1;
        }
    }

    /// <summary>
    /// Прибавляет значения другого счётчика.
    /// </summary>
    /// <param name="other">Добавляемый счётчик. Не изменяется.</param>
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

    /// <summary>
    /// Возвращает самые частые ключи.
    /// </summary>
    /// <param name="n">Наибольшее число ключей в результате.</param>
    /// <returns>Пары «ключ – количество» по убыванию количества, при равенстве – по возрастанию ключа.</returns>
    public IReadOnlyList<KeyValuePair<TKey, int>> GetTop(int n)
    {
        var results = _counts
            .OrderByDescending(c => c.Value)
            .ThenBy(c => c.Key)
            .Take(n).ToList();
        return results;
    }
}