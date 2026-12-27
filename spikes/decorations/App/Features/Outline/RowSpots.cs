using Contributions.App.General;

namespace Contributions.App.Features.Outline;

public static class RowSpots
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
