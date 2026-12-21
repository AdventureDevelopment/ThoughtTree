namespace ThoughtTree.Client.Specs.Support;

internal sealed record LinesShown
{
    public int Lines { get; init; }

    public bool IsCutWithEllipsis { get; init; }
}
