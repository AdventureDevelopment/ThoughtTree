using System.Collections.Immutable;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Parts.Message;

/// The message of the own-store version; the Fluxor version has its own.
public sealed record MessageState(ImmutableList<ItemId> Archived)
{
    public static readonly MessageState None = new([]);
}
