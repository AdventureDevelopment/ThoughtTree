using Fluxor;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed class LineListener(IOpenTree openTree, IState<OpenLine> openLine)
{
    private readonly IOpenTree openTree = openTree;

    private readonly IState<OpenLine> openLine = openLine;

    [EffectMethod]
    public async Task On(TitleChosen chosen, IDispatcher dispatcher)
    {
        var stored = this.FinishOpenLine(dispatcher);
        if (Line.Shows(this.openTree.Tree, chosen.Item))
        {
            dispatcher.Dispatch(new LineOpened(Line.On(chosen.Pane, this.openTree.Tree, chosen.Item)));
        }

        await stored.ConfigureAwait(true);
    }

    [EffectMethod]
    public async Task On(LineEntered entered, IDispatcher dispatcher)
    {
        if (this.openLine.Value.Named(entered.Line) is not { } line)
        {
            return;
        }

        var endsTheChain = line.IsEmptyAndNewIn(this.openTree.Tree);
        var stored = this.Finish(line, dispatcher);
        if (!endsTheChain)
        {
            dispatcher.Dispatch(new LineOpened(Line.Below(line.Pane, this.openTree.Tree, line.Item, this.openTree.NewItemId())));
        }

        await stored.ConfigureAwait(true);
    }

    [EffectMethod(typeof(ItemSelected))]
    public Task OnItemSelected(IDispatcher dispatcher) =>
        this.openLine.Value.Line is { } line ? this.Close(line, dispatcher) : Task.CompletedTask;

    [EffectMethod]
    public Task On(LineLeft left, IDispatcher dispatcher) =>
        this.openLine.Value.Named(left.Line) is { } line ? this.Finish(line, dispatcher) : Task.CompletedTask;

    [EffectMethod]
    public Task On(LineCancelled cancelled, IDispatcher dispatcher)
    {
        if (this.openLine.Value.Named(cancelled.Line) is not null)
        {
            dispatcher.Dispatch(new LineClosed());
        }

        return Task.CompletedTask;
    }

    [EffectMethod(typeof(PageHidden))]
    public Task OnPageHidden(IDispatcher dispatcher)
    {
        if (this.openLine.Value.Line is not { } line)
        {
            return Task.CompletedTask;
        }

        dispatcher.Dispatch(new LineContinued(line.Name));
        return this.Keep(line);
    }

    [EffectMethod]
    public Task On(KeyboardAnswered answered, IDispatcher dispatcher) => answered.Answer switch
    {
        KeyboardAnswer.Refused => this.FinishOpenLine(dispatcher),
        KeyboardAnswer.Open or KeyboardAnswer.NotNeeded => Task.CompletedTask,
    };

    [EffectMethod]
    public Task On(TreeChanged changed, IDispatcher dispatcher) =>
        this.openLine.Value.Line is { } line && !line.ShowsIn(changed.Tree) ? this.Finish(line, dispatcher) : Task.CompletedTask;

    private Task FinishOpenLine(IDispatcher dispatcher) =>
        this.openLine.Value.Line is { } line ? this.Finish(line, dispatcher) : Task.CompletedTask;

    private Task Finish(Line line, IDispatcher dispatcher)
    {
        var stored = this.Close(line, dispatcher);
        if (this.openTree.Tree.Find(line.Item) is not null)
        {
            dispatcher.Dispatch(new LineFinished(line.Pane, line.Item));
        }

        return stored;
    }

    private Task Close(Line line, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new LineClosed());
        return this.Keep(line);
    }

    private Task Keep(Line line) =>
        line.ChangesNothingIn(this.openTree.Tree) ? Task.CompletedTask : this.openTree.Add([line.ChangeOf(this.openTree.Tree, this.openTree.Stamps().First())]);
}
