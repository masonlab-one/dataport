namespace MasonLab.DataPort;

/// <summary>Counts every error and keeps the first few.</summary>
internal sealed class ErrorList(int max)
{
    private readonly List<ImportRowError> kept = [];

    public int Count { get; private set; }

    public IReadOnlyList<ImportRowError> Kept => kept;

    public void Add(ImportRowError error)
    {
        Count++;
        if (kept.Count < max)
        {
            kept.Add(error);
        }
    }
}
