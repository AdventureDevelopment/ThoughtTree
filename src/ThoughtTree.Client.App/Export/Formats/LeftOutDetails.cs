using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export.Formats;

internal sealed class LeftOutDetails
{
    private readonly OrderedDictionary<string, HashSet<int>> owners = new(StringComparer.Ordinal);

    public IReadOnlyList<LeftOutDetail> Counted => this.owners.Select(detail => new LeftOutDetail(new DetailKind(detail.Key), new ItemCount(detail.Value.Count))).ToList();

    public void Add(string kind, int owner)
    {
        if (!this.owners.TryGetValue(kind, out var known))
        {
            known = [];
            this.owners.Add(kind, known);
        }

        known.Add(owner);
    }
}
