using System.Collections.Immutable;
using System.Reflection;
using Contributions.App.Features.Where;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;
using Shouldly;
using Xunit;

namespace Contributions.Tests;

/// A contributor added last, and what shows a mistake in one.
public sealed class Mistakes
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    [Fact]
    public void A_contributor_added_last_shows_and_hears_of_another_item()
    {
        var screen = new Screen(null, new WhereEntry());
        screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome #Travel");

        screen.Elsewhere(new Renamed(Elsewhere, new("travel"), "Journeys"));

        screen.RowsOf(PaneId.Left).Skip(4).ShouldBe(["Journeys", "  Rome #Journeys", "  Lisbon #Journeys", "Notebook"]);
    }

    [Fact]
    public void One_that_reads_another_item_without_saying_so_keeps_the_old_look()
    {
        var screen = new Screen(null, new Planted<HiddenReader>());

        screen.Elsewhere(new Renamed(Elsewhere, new("travel"), "Journeys"));

        screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome #Travel");
    }

    [Fact]
    public void One_that_changes_its_own_set_in_place_keeps_the_old_look()
    {
        var screen = new Screen(null, new Planted<ChangesInPlace>());
        screen.GoTo("rome");

        screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome");
    }

    [Fact]
    public void One_that_never_equals_itself_shows_right_but_works_every_time()
    {
        var screen = new Screen(null, new Planted<NeverEqual>());
        screen.OpenTitle("rome");
        NeverEqual.Asked = 0;
        screen.Told.Clear();
        screen.Type("R");

        screen.Told.ShouldBeEmpty();
        NeverEqual.Asked.ShouldBeGreaterThanOrEqualTo(16);
    }

    [Fact]
    public void Asked_twice_a_contributor_says_the_same() => SayingSomethingElse(new Screen()).ShouldBeEmpty();

    [Fact]
    public void A_planted_one_that_does_not_is_found() => SayingSomethingElse(new Screen(null, new Planted<NeverEqual>())).ShouldBe(["NeverEqual"]);

    /// Nothing finds this one but a spec of its own behaviour.
    [Fact]
    public void One_whose_looks_depend_on_how_many_are_marked_keeps_the_old_look()
    {
        var screen = new Screen(null, new Planted<CountsTheMarked>());
        screen.GoTo("rome");
        screen.Choose("star");
        screen.GoTo("travel");
        screen.Choose("star");

        screen.RowsOf(PaneId.Left).ElementAt(5).ShouldBe("  Rome ★ #1");
        screen.RowsOf(PaneId.Left).ElementAt(4).ShouldBe("Travel ★ #2");
    }

    /// It is not kept apart from the others: the first tap in any test fails.
    [Fact]
    public void One_that_throws_stops_the_tap_that_drew_it() =>
        Should.Throw<InvalidOperationException>(() => new Screen(null, new Planted<Throws>()).Choose("select")).Message.ShouldBe("a mistake");

    [Fact]
    public void Looks_are_data() => LooksThatHoldMore(typeof(IDecorator).Assembly).ShouldBeEmpty();

    [Fact]
    public void Planted_looks_that_hold_more_are_found() =>
        LooksThatHoldMore(typeof(Mistakes).Assembly).ShouldBe(["HiddenReader.Reading", "ChangesInPlace.Current", "NeverEqual.Listed"], ignoreOrder: true);

    private static List<string> SayingSomethingElse(Screen screen)
    {
        screen.GoTo("rome");
        screen.Choose("star");
        screen.Choose("tag");
        screen.Tap("rome", Look.Chip);
        screen.Search("r");
        screen.Choose("select");
        return [.. screen.Contributors.Where(one => Enum.GetValues<PaneId>().Any(pane => one.In(pane) != one.In(pane))).Select(one => one.GetType().Name)];
    }

    private static List<string> LooksThatHoldMore(Assembly assembly) =>
    [
        .. assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(Looks)))
            .Where(type => type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Any(field => !IsData(field.FieldType)))
            .Select(type => $"{type.DeclaringType?.Name}.{type.Name}"),
    ];

    private static bool IsData(Type type) => type == typeof(string) || type.IsValueType || type == typeof(Tree) || type.Namespace == typeof(ImmutableHashSet<>).Namespace;
}

public sealed class Planted<TDecorator> : IEntry
    where TDecorator : class, IDecorator
{
    public string Name => "planted";

    public void Register(Registry registry) => registry.Decorates<TDecorator>();
}

public sealed class HiddenReader(IState<TreeState> tree) : IDecorator
{
    private readonly IState<TreeState> tree = tree;

    public Looks? In(PaneId pane) => new Reading(this.tree);

    private sealed record Reading(IState<TreeState> Tree) : Looks
    {
        public override IEnumerable<Decoration> Of(Item item) =>
            item.Parent is { } parent ? [new Mark(new("hidden"), Spot.AfterTitle, Look.Chip, this.Tree.Value.Tree.Find(parent)!.Title, "")] : [];
    }
}

public sealed class ChangesInPlace : IDecorator
{
    private readonly HashSet<ItemId> marked = [];

    public ChangesInPlace(IActionSubscriber events) => events.SubscribeToAction<RowFocused>(this, focused => this.marked.Add(new(focused.Row.Value)));

    public Looks? In(PaneId pane) => new Current(this.marked);

    private sealed record Current(HashSet<ItemId> Items) : Looks
    {
        public override IEnumerable<Decoration> Of(Item item) => this.Items.Contains(item.Id) ? [new WholeRow(RowLook.Faded)] : [];
    }
}

public sealed class NeverEqual : IDecorator
{
    public static int Asked { get; set; }

    public Looks? In(PaneId pane) => new Listed([new("rome")]);

    private sealed record Listed(IReadOnlyList<ItemId> Items) : Looks
    {
        public override IEnumerable<Decoration> Of(Item item)
        {
            Asked++;
            return this.Items.Contains(item.Id) ? [new WholeRow(RowLook.Faded)] : [];
        }
    }
}

public sealed class CountsTheMarked(IState<App.Features.Star.StarState> stars) : IDecorator
{
    private readonly IState<App.Features.Star.StarState> stars = stars;

    public Looks? In(PaneId pane) => new Counting { Marked = this.stars.Value.Items };

    private sealed record Counting : Looks
    {
        public override IEnumerable<Decoration> Of(Item item) =>
            this.Marked.Contains(item.Id) ? [new Mark(new("counts"), Spot.AfterTitle, Look.Chip, $"{this.Marked.Count}", "")] : [];
    }
}

public sealed class Throws : IDecorator
{
    public Looks? In(PaneId pane) => new Throwing();

    private sealed record Throwing : Looks
    {
        public override IEnumerable<Decoration> Of(Item item) => throw new InvalidOperationException("a mistake");
    }
}
