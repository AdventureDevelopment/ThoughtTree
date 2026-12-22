namespace ThoughtTree.Contracts.Export;

internal sealed class LeftOutDetails
{
    private readonly OrderedDictionary<string, int> counts = new(StringComparer.Ordinal);

    public IReadOnlyList<LeftOutDetail> Counted => this.counts.Select(detail => new LeftOutDetail(detail.Key, detail.Value)).ToList();

    public void Add(string kind) => this.counts[kind] = this.counts.GetValueOrDefault(kind) + 1;
}
