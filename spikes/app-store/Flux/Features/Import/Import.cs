using AppStore.Shared;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using Fluxor;

namespace AppStore.Flux.Features.Import;

public sealed record StartImport;

public sealed record AnswerImport(bool Yes);

public sealed record CancelImport;

public sealed class ImportCommandEffects(IState<ImportState> import, Ports ports)
{
    private readonly IState<ImportState> import = import;
    private readonly Ports ports = ports;

    [EffectMethod(typeof(StartImport))]
    public Task HandleStart(IDispatcher dispatcher)
    {
        if (this.import.Value is NoImport)
        {
            dispatcher.Dispatch(new ImportStarted(this.ports.Ids.NextAction()));
        }

        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task Handle(AnswerImport command, IDispatcher dispatcher)
    {
        if (this.import.Value is AskingUser step)
        {
            dispatcher.Dispatch(new SheetClosed(ImportPreparation.Sheet));
            dispatcher.Dispatch(command.Yes ? new ImportConfirmed(step.Run, this.ports.Tree.Tree.Version) : new ImportCancelled(step.Run));
        }

        return Task.CompletedTask;
    }

    [EffectMethod(typeof(CancelImport))]
    public Task HandleCancel(IDispatcher dispatcher)
    {
        switch (this.import.Value)
        {
            case ReadingFile step:
                dispatcher.Dispatch(new ImportCancelled(step.Run));
                break;
            case AskingUser step:
                dispatcher.Dispatch(new SheetClosed(ImportPreparation.Sheet));
                dispatcher.Dispatch(new ImportCancelled(step.Run));
                break;
            case Preparing step:
                dispatcher.Dispatch(new ImportCancelled(step.Run));
                break;
        }

        return Task.CompletedTask;
    }
}

/// The saga: one effect per step, the step in the import state.
public sealed class ImportEffects(IState<ImportState> import, Ports ports)
{
    private readonly IState<ImportState> import = import;
    private readonly Ports ports = ports;

    [EffectMethod]
    public async Task ReadFile(ImportStarted happened, IDispatcher dispatcher)
    {
        var count = await this.ports.File.Read();
        if (this.import.Value is ReadingFile step && step.Run == happened.Run)
        {
            dispatcher.Dispatch(new ImportFileRead(step.Run, count));
            dispatcher.Dispatch(new SheetReady(ImportPreparation.Sheet));
        }
    }

    [EffectMethod]
    public Task On(ImportConfirmed happened, IDispatcher dispatcher) => this.PreparePart(happened, dispatcher);

    [EffectMethod]
    public Task On(ImportPartPrepared happened, IDispatcher dispatcher) => this.PreparePart(happened, dispatcher);

    [EffectMethod]
    public Task On(ImportOvertaken happened, IDispatcher dispatcher) => this.PreparePart(happened, dispatcher);

    [EffectMethod]
    public async Task HangIn(ImportPrepared happened, IDispatcher dispatcher)
    {
        if (this.import.Value is not HangingIn step || step.Run != happened.Run)
        {
            return;
        }

        var overtakenBy = step.TreeVersion;
        await this.ports.Tree.Write(Origin.ThisDevice, tree =>
        {
            overtakenBy = tree.Version;
            return tree.Version == step.TreeVersion ? step.Prepared : [];
        });
        dispatcher.Dispatch(overtakenBy == step.TreeVersion ? new ImportFinished(step.Run) : new ImportOvertaken(step.Run, overtakenBy));
    }

    private async Task PreparePart(ImportEvent happened, IDispatcher dispatcher)
    {
        await this.ports.Pace.NextTurn();
        if (this.import.Value is not Preparing step || step.Run != happened.Run)
        {
            return;
        }

        var tree = this.ports.Tree.Tree;
        dispatcher.Dispatch(step switch
        {
            _ when step.TreeVersion != tree.Version => new ImportOvertaken(step.Run, tree.Version),
            _ when step.Prepared.Count < step.Count => new ImportPartPrepared(step.Run, ImportPreparation.NextPart(step, tree, this.ports.Ids)),
            _ => new ImportPrepared(step.Run),
        });
    }
}
