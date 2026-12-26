using AppStore.Own.Listeners;
using AppStore.Own.Slices;
using AppStore.Shared;
using AppStore.Shared.Events;
using AppStore.Shared.States;

namespace AppStore.Own.Features.Import;

/// One method per step. The step is in the import slice; nothing is remembered here, so a cancelled run simply finds no step.
public sealed class ImportSaga(Store.Store store, Ports ports)
{
    private readonly Store.Store store = store;
    private readonly Ports ports = ports;

    private ImportState Step => this.store.States.Of(Keys.Import);

    public void Hear(Hearing hearing)
    {
        hearing.Of<ImportStarted>(this.ReadFile);
        hearing.Of<ImportConfirmed>(this.PreparePart);
        hearing.Of<ImportPartPrepared>(this.PreparePart);
        hearing.Of<ImportOvertaken>(this.PreparePart);
        hearing.Of<ImportPrepared>(this.HangIn);
    }

    private async Task ReadFile(ImportEvent happened)
    {
        var count = await this.ports.File.Read();
        if (this.Step is ReadingFile step && step.Run == happened.Run)
        {
            this.store.Take(new ImportFileRead(step.Run, count));
            this.store.Take(new SheetReady(ImportPreparation.Sheet));
        }
    }

    private async Task PreparePart(ImportEvent happened)
    {
        await this.ports.Pace.NextTurn();
        if (this.Step is not Preparing step || step.Run != happened.Run)
        {
            return;
        }

        var tree = this.ports.Tree.Tree;
        this.store.Take(step switch
        {
            _ when step.TreeVersion != tree.Version => new ImportOvertaken(step.Run, tree.Version),
            _ when step.Prepared.Count < step.Count => new ImportPartPrepared(step.Run, ImportPreparation.NextPart(step, tree, this.ports.Ids)),
            _ => new ImportPrepared(step.Run),
        });
    }

    private async Task HangIn(ImportEvent happened)
    {
        if (this.Step is not HangingIn step || step.Run != happened.Run)
        {
            return;
        }

        var overtakenBy = step.TreeVersion;
        await this.ports.Tree.Write(Origin.ThisDevice, tree =>
        {
            overtakenBy = tree.Version;
            return tree.Version == step.TreeVersion ? step.Prepared : [];
        });
        this.store.Take(overtakenBy == step.TreeVersion ? new ImportFinished(step.Run) : new ImportOvertaken(step.Run, overtakenBy));
    }
}
