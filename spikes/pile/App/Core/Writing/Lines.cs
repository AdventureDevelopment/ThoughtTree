using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Core.Writing;

/// Who opened a line. The lines only compare it.
public readonly record struct Opener(string Name)
{
    /// Of the title a page has. While it is written, the page stays, whatever happens to its item.
    public static Opener OfTheTitle(Page page) => new(page.Name.Value);
}

public sealed record OpenedLine(Opener By, Line Line);

/// Pressed in the field of this item; a field that is no longer written in still reports that it was left.
public sealed record LineKeyPressed(Opener By, RowKey Item, LineKey Key) : IEvent;

/// The user took the keyboard out of the field.
public sealed record LineLeft(Opener By) : IEvent;

public sealed record LinesChanged(ImmutableList<OpenedLine> Open) : IEvent
{
    public Line? Of(Opener opener) => new LinesState(this.Open).Of(opener);
}

/// The last one is written in; the ones before it go on when it ends.
public sealed record LinesState(ImmutableList<OpenedLine> Open)
{
    public OpenedLine? Written => this.Open.LastOrDefault();

    public Line? Of(Opener opener) => this.Open.FindLast(line => line.By == opener)?.Line;
}

/// The port through which the browser tells the line that the page went to the background (D-94).
public interface IPageVisibility
{
    event Action? Hidden;
}

public sealed class LinesFeature : Feature<LinesState>
{
    public override string GetName() => "lines";

    protected override LinesState GetInitialState() => new([]);
}

public static class LinesReducers
{
    [ReducerMethod]
    public static LinesState On(LinesState state, LinesChanged changed) => new(changed.Open);
}

/// Opens, changes and ends the lines, and writes what comes of it into the tree. Whoever ends the writing and then does something calls it directly:
/// as an event of its own, the end would come after what follows. Its lines are ahead of the state while events wait, so nothing is saved twice.
public sealed class LineKeeper(TreeStore tree, INames names, IEnumerable<ITitleMark> marks, IEnumerable<ISorting> sorting, IDispatcher dispatcher)
{
    private readonly TreeStore tree = tree;
    private readonly INames names = names;
    private readonly IReadOnlyList<ITitleMark> marks = [.. marks];
    private readonly IReadOnlyList<ISorting> sorting = [.. sorting];
    private readonly IDispatcher dispatcher = dispatcher;
    private ImmutableList<OpenedLine> open = [];

    public OpenedLine? Written => this.open.LastOrDefault();

    /// Nothing is written while sorting is on.
    public void Open(OpenedLine line, Opening opening)
    {
        if (this.sorting.IsOn())
        {
            return;
        }

        if (opening is Opening.Over)
        {
            this.Press(new SaveAndGoOn());
        }
        else
        {
            this.End();
        }

        this.Now(this.open.Add(line), []);
    }

    /// Asked after every event, so nobody has to say that sorting began.
    public void EndIfSorting()
    {
        if (this.Written is not null && this.sorting.IsOn())
        {
            this.End();
        }
    }

    /// Saves what is written and ends it. The ones below were saved when something opened over them.
    public void End()
    {
        if (this.Written is { } written)
        {
            this.Now([], this.After(written, new Leave()).Events);
        }
    }

    /// Only the line of this opener, if it is the one written in; one that waits below goes on.
    public void End(Opener by)
    {
        if (this.Written?.By == by)
        {
            this.Press(new Leave());
        }
    }

    public void Press(LineKey key)
    {
        if (this.Written is { } written)
        {
            var (line, events) = this.After(written, key);
            var below = this.open.RemoveAt(this.open.Count - 1);
            this.Now(line is null ? below : below.Add(written with { Line = line }), events);
        }
    }

    private Step After(OpenedLine written, LineKey key) => written.Line.After(key, new LineWorld(this.tree.Tree, this.names, this.marks));

    private void Now(ImmutableList<OpenedLine> open, IReadOnlyList<TreeEvent> events)
    {
        this.open = open;
        this.tree.Write(events);
        this.dispatcher.Dispatch(new LinesChanged(open));
    }
}

public sealed class LinesEffects
{
    private readonly LineKeeper keeper;
    private readonly ILiesOver? over;

    public LinesEffects(LineKeeper keeper, IEnumerable<ILiesOver> over, IPageVisibility page)
    {
        (this.keeper, this.over) = (keeper, over.SingleOrDefault());
        page.Hidden += () => keeper.Press(new SaveAndGoOn());
    }

    [EffectMethod(typeof(IEvent))]
    public Task OnEvent(IDispatcher dispatcher)
    {
        this.keeper.EndIfSorting();
        return Task.CompletedTask;
    }

    /// What lies over the page took the keyboard, not the user: the line goes on.
    [EffectMethod]
    public Task On(LineKeyPressed pressed, IDispatcher dispatcher)
    {
        if (this.keeper.Written is not { } written || written.By != pressed.By || written.Line.Item != pressed.Item.Item || (pressed.Key is Leave && this.over?.Lies == true))
        {
            return Task.CompletedTask;
        }

        if (pressed.Key is Leave)
        {
            dispatcher.Dispatch(new LineLeft(pressed.By));
        }

        this.keeper.Press(pressed.Key);
        return Task.CompletedTask;
    }

    /// Something the user opens lies over the line, and the line goes on when it closes. What comes by itself waits anyway.
    [EffectMethod]
    public Task On(IOpensOverlay wanted, IDispatcher dispatcher)
    {
        if (wanted.By is WantedBy.User)
        {
            this.keeper.Press(new SaveAndGoOn());
        }

        return Task.CompletedTask;
    }

    /// The user is on a row now, for example by a link.
    [EffectMethod(typeof(RowFocused))]
    public Task OnFocused(IDispatcher dispatcher)
    {
        this.keeper.End();
        return Task.CompletedTask;
    }

    /// Who archives the item themselves is done with its title; by another device it does not vanish under the writer.
    [EffectMethod]
    public Task On(TreeEventsArrived arrived, IDispatcher dispatcher)
    {
        if (arrived.From is Origin.Here && arrived.Events.OfType<Archived>().Any() && this.keeper.Written is { Line: { New: null } line } && !arrived.Tree.Shows(line.Item))
        {
            this.keeper.Press(new Leave());
        }

        return Task.CompletedTask;
    }
}

public sealed record LineView(RowKey Item, string Text, bool HasKeyboard, IReadOnlyList<Suggestion> Suggestions);

/// What the field of an opener shows; asked after an event, when all states have taken it.
public sealed class LineDisplay(IState<LinesState> lines, TreeStore tree, IEnumerable<ITitleMark> marks, IEnumerable<ILiesOver> over)
{
    private readonly IState<LinesState> lines = lines;
    private readonly ILiesOver? over = over.SingleOrDefault();

    private readonly TreeStore tree = tree;
    private readonly IReadOnlyList<ITitleMark> marks = [.. marks];
    private (string Text, LineBegan Began, Tree Tree, IReadOnlyList<Suggestion> Suggestions) suggested = ("", LineBegan.AsANewOne, Tree.Empty, []);

    public LineView? Of(Opener opener)
    {
        if (this.lines.Value.Of(opener) is not { } line)
        {
            return null;
        }

        var hasKeyboard = this.lines.Value.Written!.By == opener && this.over?.Lies != true;
        return new LineView(RowKey.Of(line.Item), line.Text, hasKeyboard, hasKeyboard ? this.SuggestionsFor(line.Text, line.Began) : []);
    }

    private IReadOnlyList<Suggestion> SuggestionsFor(string text, LineBegan began)
    {
        var now = this.tree.Tree;
        if (this.suggested.Text != text || this.suggested.Began != began || !ReferenceEquals(this.suggested.Tree, now))
        {
            var fresh = this.marks.SelectMany(mark => mark.Suggest(text, began, now)).ToList();
            this.suggested = (text, began, now, fresh.SequenceEqual(this.suggested.Suggestions) ? this.suggested.Suggestions : fresh);
        }

        return this.suggested.Suggestions;
    }
}
