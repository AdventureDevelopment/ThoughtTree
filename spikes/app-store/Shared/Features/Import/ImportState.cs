using System.Collections.Immutable;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Features.Import;

/// The step the import is at. The saga reads it, the display shows it.
public abstract record ImportState
{
    public static readonly ImportState Idle = new NoImport();
}

public sealed record NoImport : ImportState;

public sealed record ReadingFile(ActionId Run) : ImportState;

public sealed record AskingUser(ActionId Run, int Count) : ImportState;

public sealed record Preparing(ActionId Run, int Count, int TreeVersion, ImmutableList<Created> Prepared) : ImportState;

public sealed record HangingIn(ActionId Run, int Count, int TreeVersion, ImmutableList<Created> Prepared) : ImportState;
