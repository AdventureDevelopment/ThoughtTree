namespace Contributions.App.General;

/// Which looks show when several want the same spot: the same in a row of the outline and at a node of the map.
public static class Spots
{
    /// Before the title there is room for one: the first of these looks wins.
    private static readonly IReadOnlyList<Look> BeforeTitle = [Look.FullCircle, Look.EmptyCircle, Look.Star];

    public static IReadOnlyList<Decoration> Shown(IEnumerable<Decoration> wanted)
    {
        var all = wanted.ToList();
        var first = all.OfType<Mark>().Where(mark => mark.Spot is Spot.BeforeTitle).MinBy(mark => BeforeTitle.Index().First(look => look.Item == mark.Look).Index);
        return [.. all.Where(decoration => decoration is not Mark { Spot: Spot.BeforeTitle } || ReferenceEquals(decoration, first))];
    }
}
