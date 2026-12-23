namespace LogAnalyzer;

/// <summary>
/// Статистика времени выполнения для одного источника, в миллисекундах.
/// </summary>
public class DurationStats
{
    /// <summary>
    /// Сумма всех значений.
    /// </summary>
    public long TotalDuration { get; private set; }

    /// <summary>
    /// Сколько значений учтено.
    /// </summary>
    public long Count { get; private set; }

    /// <summary>
    /// Наибольшее значение или 0, если значений нет.
    /// </summary>
    public long MaxDuration { get; private set; }

    /// <summary>
    /// Среднее значение или 0, если значений нет.
    /// </summary>
    public double Average => Count == 0 ? 0 : (double)TotalDuration / Count;

    /// <summary>
    /// Учитывает время выполнения из одной записи.
    /// </summary>
    /// <param name="duration">Время выполнения в миллисекундах.</param>
    public void Add(long duration)
    {
        TotalDuration += duration;
        Count++;

        if (Count == 1 || duration > MaxDuration)
        {
            MaxDuration = duration;
        }
    }

    /// <summary>
    /// Прибавляет статистику того же источника из другого файла.
    /// </summary>
    /// <param name="other">Добавляемая статистика. Не изменяется.</param>
    public void Merge(DurationStats other)
    {
        TotalDuration += other.TotalDuration;
        Count += other.Count;

        if (other.Count > 0 && (Count == other.Count || other.MaxDuration > MaxDuration))
        {
            MaxDuration = other.MaxDuration;
        }
    }
}
