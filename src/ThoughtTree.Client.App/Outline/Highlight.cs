namespace ThoughtTree.Client.App.Outline;

internal sealed record Highlight<TEntry>
{
    private Highlight(IReadOnlyList<TEntry> entries, int index)
    {
        this.Entries = entries;
        this.Index = index;
    }

    public IReadOnlyList<TEntry> Entries { get; }

    public TEntry Entry => this.Entries[this.Index];

    private int Index { get; init; }

    public static Highlight<TEntry> First(IReadOnlyList<TEntry> entries)
    {
        ArgumentOutOfRangeException.ThrowIfZero(entries.Count);
        return new(entries, 0);
    }

    public Highlight<TEntry> Next() => this.MovedBy(1);

    public Highlight<TEntry> Previous() => this.MovedBy(-1);

    private Highlight<TEntry> MovedBy(int step) => this with { Index = (this.Index + step + this.Entries.Count) % this.Entries.Count };
}
