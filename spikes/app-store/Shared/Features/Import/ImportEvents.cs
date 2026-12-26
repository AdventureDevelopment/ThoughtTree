using AppStore.Shared.Events;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Features.Import;

/// Each names its run, so a step that comes back late cannot change a newer import.
public abstract record ImportEvent(ActionId Run) : IEvent;

public sealed record ImportStarted(ActionId Run) : ImportEvent(Run);

public sealed record ImportFileRead(ActionId Run, int Count) : ImportEvent(Run);

public sealed record ImportConfirmed(ActionId Run, int TreeVersion) : ImportEvent(Run);

public sealed record ImportPartPrepared(ActionId Run, IReadOnlyList<Created> Part) : ImportEvent(Run);

public sealed record ImportOvertaken(ActionId Run, int TreeVersion) : ImportEvent(Run);

public sealed record ImportPrepared(ActionId Run) : ImportEvent(Run);

public sealed record ImportFinished(ActionId Run) : ImportEvent(Run);

public sealed record ImportCancelled(ActionId Run) : ImportEvent(Run);
