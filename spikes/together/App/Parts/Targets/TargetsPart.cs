using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Parts.Targets;

/// The one spot that works out which items a command is about. It keeps nothing.
public sealed class TargetsPart(IEnumerable<ISelectedItem> selected, IEnumerable<IPickedItems> picked) : ITargets
{
    private readonly IReadOnlyList<ISelectedItem> selected = [.. selected];
    private readonly IPickedItems? picked = picked.SingleOrDefault();

    public Target Of(PaneId pane) => new(pane, (this.picked?.In(pane), this.selected.Select(one => one.In(pane)).FirstOrDefault(item => item is not null)) switch
    {
        ({ } several, _) => [.. several],
        (_, { } one) => [one],
        _ => [],
    });

    public Target Of(PaneId pane, ItemId item) => new(pane, this.picked?.In(pane) is { } several && several.Contains(item) ? [.. several] : [item]);
}

public sealed class TargetsEntry : IEntry
{
    public string Name => "targets";

    public void Register(Registry registry) => registry.Brings<ITargets, TargetsPart>();
}
