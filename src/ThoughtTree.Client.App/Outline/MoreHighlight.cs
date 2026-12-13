namespace ThoughtTree.Client.App.Outline;

internal sealed record MoreHighlight
{
    private readonly int index;

    private MoreHighlight(int index) => this.index = index;

    public static MoreHighlight First { get; } = new(0);

    public MoreEntry Entry => MoreEntries.All[this.index];

    public MoreHighlight Next() => this.MovedBy(1);

    public MoreHighlight Previous() => this.MovedBy(-1);

    private MoreHighlight MovedBy(int step)
    {
        var count = MoreEntries.All.Count;
        return new((this.index + step + count) % count);
    }
}
