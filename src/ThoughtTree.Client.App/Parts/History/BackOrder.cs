using System.Collections.Immutable;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.History;

internal sealed record BackOrder(ImmutableList<OpenThing> FirstOpenedFirst)
{
    public static BackOrder Empty { get; } = new([]);

    public BackOrder Following(IReadOnlyList<OpenThing> open) =>
        new([.. this.FirstOpenedFirst.Where(open.Contains), .. open.Where(thing => !this.FirstOpenedFirst.Contains(thing))]);

    public bool Holds(IReadOnlyList<OpenThing> open) => this.FirstOpenedFirst.Count == open.Count && open.All(this.FirstOpenedFirst.Contains);
}
