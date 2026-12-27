using LineSpike.Domain;

namespace LineSpike.App.General;

public interface IEvent;

public sealed record TreeChanged(Tree Tree) : IEvent;

/// What the device kept of the app before a reload, by the name of its keeper.
public sealed record Rehydrated(IReadOnlyDictionary<string, string> Kept) : IEvent;

public sealed record PageHidden : IEvent;
