namespace LogAnalyzer;

public class DurationStats
{
    public long TotalDuration { get; private set; }
    public long Count { get; private set; }
    public long MaxDuration { get; private set; }

    public double Average => Count == 0 ? 0 : Math.Round((double)TotalDuration / Count, 1);

    public void Add(long duration)
    {
        TotalDuration += duration;
        Count++;

        if (Count == 1 || duration > MaxDuration)
        {
            MaxDuration = duration;
        }
    }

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
