using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Core.Writing;

/// Who opened a line. The lines only compare it.
public readonly record struct Opener(string Name);

public sealed record OpenedLine(Opener By, Line Line);

public sealed record OpenLine(OpenedLine Line, Opening Opening);

/// Saves what is written and ends it.
public sealed record EndWriting;

/// Ends the line of this opener, if it is the one written in; one that waits below goes on.
public sealed record EndLine(Opener By);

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

public sealed class LinesEffects
{
    private readonly IState<LinesState> lines;
    private readonly TreeStore tree;
    private readonly INames names;
    private readonly IReadOnlyList<ITitleMark> marks;
    private readonly ILiesOver? over;

    public LinesEffects(IState<LinesState> lines, TreeStore tree, INames names, IEnumerable<ITitleMark> marks, IEnumerable<ILiesOver> over, IPageVisibility page, IDispatcher dispatcher)
    {
        (this.lines, this.tree, this.names, this.marks, this.over) = (lines, tree, names, [.. marks], over.SingleOrDefault());
        page.Hidden += () => this.SaveAndGoOn(dispatcher);
    }

    [EffectMethod]
    public Task On(OpenLine open, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new LinesChanged((open.Opening is Opening.Over ? this.After(new SaveAndGoOn()) : this.AfterAllEnded()).Add(open.Line)));
        return Task.CompletedTask;
    }

    [EffectMethod(typeof(EndWriting))]
    public Task OnEnd(IDispatcher dispatcher) => this.EndAll(dispatcher);

    [EffectMethod]
    public Task On(EndLine end, IDispatcher dispatcher)
    {
        if (this.lines.Value.Written?.By == end.By)
        {
            dispatcher.Dispatch(new LinesChanged(this.After(new Leave())));
        }

        return Task.CompletedTask;
    }

    /// What lies over the page took the keyboard, not the user: the line goes on.
    [EffectMethod]
    public Task On(LineKeyPressed pressed, IDispatcher dispatcher)
    {
        if (this.lines.Value.Written is not { } written || written.By != pressed.By || written.Line.Item != pressed.Item.Item || (pressed.Key is Leave && this.over?.Lies == true))
        {
            return Task.CompletedTask;
        }

        if (pressed.Key is Leave)
        {
            dispatcher.Dispatch(new LineLeft(pressed.By));
        }

        dispatcher.Dispatch(new LinesChanged(this.After(pressed.Key)));
        return Task.CompletedTask;
    }

    /// Something the user opens lies over the line, and the line goes on when it closes. What comes by itself waits anyway.
    [EffectMethod]
    public Task On(IOpensOverlay wanted, IDispatcher dispatcher) => wanted.By is WantedBy.User ? this.SaveAndGoOn(dispatcher) : Task.CompletedTask;

    /// The user is on a row now, for example by a link.
    [EffectMethod(typeof(RowFocused))]
    public Task OnFocused(IDispatcher dispatcher) => this.EndAll(dispatcher);

    /// Who archives the item themselves is done with its title; by another device it does not vanish under the writer.
    [EffectMethod]
    public Task On(TreeEventsArrived arrived, IDispatcher dispatcher)
    {
        if (arrived.From is Origin.Here && arrived.Events.OfType<Archived>().Any() && this.lines.Value.Written is { Line: { New: null } line } && !arrived.Tree.Shows(line.Item))
        {
            dispatcher.Dispatch(new LinesChanged(this.After(new Leave())));
        }

        return Task.CompletedTask;
    }

    private Task SaveAndGoOn(IDispatcher dispatcher)
    {
        if (this.lines.Value.Written is not null)
        {
            dispatcher.Dispatch(new LinesChanged(this.After(new SaveAndGoOn())));
        }

        return Task.CompletedTask;
    }

    private Task EndAll(IDispatcher dispatcher)
    {
        if (this.lines.Value.Written is not null)
        {
            dispatcher.Dispatch(new LinesChanged(this.AfterAllEnded()));
        }

        return Task.CompletedTask;
    }

    /// The ones below were saved when something opened over them.
    private ImmutableList<OpenedLine> AfterAllEnded()
    {
        this.After(new Leave());
        return [];
    }

    private ImmutableList<OpenedLine> After(LineKey key)
    {
        if (this.lines.Value.Written is not { } written)
        {
            return [];
        }

        var (line, events) = written.Line.After(key, new LineWorld(this.tree.Tree, this.names, this.marks));
        this.tree.Write(events);
        var below = this.lines.Value.Open.RemoveAt(this.lines.Value.Open.Count - 1);
        return line is null ? below : below.Add(written with { Line = line });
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
    private (string Text, Tree Tree, IReadOnlyList<Suggestion> Suggestions) suggested = ("", Tree.Empty, []);

    public LineView? Of(Opener opener)
    {
        if (this.lines.Value.Of(opener) is not { } line)
        {
            return null;
        }

        var hasKeyboard = this.lines.Value.Written!.By == opener && this.over?.Lies != true;
        return new LineView(RowKey.Of(line.Item), line.Text, hasKeyboard, hasKeyboard ? this.SuggestionsFor(line.Text) : []);
    }

    private IReadOnlyList<Suggestion> SuggestionsFor(string text)
    {
        var now = this.tree.Tree;
        if (this.suggested.Text != text || !ReferenceEquals(this.suggested.Tree, now))
        {
            var fresh = this.marks.SelectMany(mark => mark.Suggest(text, now)).ToList();
            this.suggested = (text, now, fresh.SequenceEqual(this.suggested.Suggestions) ? this.suggested.Suggestions : fresh);
        }

        return this.suggested.Suggestions;
    }
}
