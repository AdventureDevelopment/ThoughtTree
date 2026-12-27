using System.Collections.Immutable;
using Contributions.App.General;

namespace Contributions.App.Core;

/// What somebody remembers for the page that shows in a pane, and for the pages below until they show again.
public sealed record PerPage<T>(ImmutableDictionary<PaneId, T> Shown, ImmutableDictionary<OpenedName, T> Below)
    where T : class
{
    public static readonly PerPage<T> Empty = new(ImmutableDictionary<PaneId, T>.Empty, ImmutableDictionary<OpenedName, T>.Empty);

    public T? In(PaneId pane) => this.Shown.GetValueOrDefault(pane);

    public PerPage<T> With(PaneId pane, T value) => this with { Shown = this.Shown.SetItem(pane, value) };

    /// The same change to all of them.
    public PerPage<T> Each(Func<T, T> change) => new(this.Shown.ToImmutableDictionary(one => one.Key, one => change(one.Value)), this.Below.ToImmutableDictionary(one => one.Key, one => change(one.Value)));

    /// Begins: what a new page starts with, given what was remembered for the one it covers.
    public PerPage<T> After(PileChanged changed, Func<T?, T?> begins)
    {
        var (before, now) = (changed.Before[^1].Name, changed.Now[^1].Name);
        var below = this.Below.RemoveRange(changed.Before.Except(changed.Now).Select(page => page.Name));
        if (before == now)
        {
            return this with { Below = below };
        }

        var covered = this.In(changed.Pane);
        var shows = below.TryGetValue(now, out var known) ? known : begins(covered);
        below = covered is not null && changed.Now.Exists(page => page.Name == before) ? below.SetItem(before, covered) : below;
        return new(shows is null ? this.Shown.Remove(changed.Pane) : this.Shown.SetItem(changed.Pane, shows), below.Remove(now));
    }
}
