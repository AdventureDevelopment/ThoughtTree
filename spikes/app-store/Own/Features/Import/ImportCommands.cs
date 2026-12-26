using AppStore.Own.Commands;
using AppStore.Own.Slices;
using AppStore.Own.Store;
using AppStore.Shared;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Own.Features.Import;

public sealed record StartImport : IAppCommand
{
    public IReadOnlyList<IEvent> Decide(States states, Tree tree, IIds ids) =>
        states.Of(Keys.Import) is NoImport ? [new ImportStarted(ids.NextAction())] : [];
}

public sealed record AnswerImport(bool Yes) : IAppCommand
{
    public IReadOnlyList<IEvent> Decide(States states, Tree tree, IIds ids) => states.Of(Keys.Import) is AskingUser step
        ? [new SheetClosed(ImportPreparation.Sheet), this.Yes ? new ImportConfirmed(step.Run, tree.Version) : new ImportCancelled(step.Run)]
        : [];
}

public sealed record CancelImport : IAppCommand
{
    public IReadOnlyList<IEvent> Decide(States states, Tree tree, IIds ids) => states.Of(Keys.Import) switch
    {
        ReadingFile step => [new ImportCancelled(step.Run)],
        AskingUser step => [new SheetClosed(ImportPreparation.Sheet), new ImportCancelled(step.Run)],
        Preparing step => [new ImportCancelled(step.Run)],
        _ => [],
    };
}
