using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Flux.General;

/// Who opened a title for writing. Whoever it was hears its own name again and decides what the written title means.
public readonly record struct WriterId(string Value);

/// The item need not exist yet: a writer that adds one chooses its id first, so finishing twice adds it once.
public sealed record TitleOpened(WriterId Writer, PaneId Pane, ItemId Item, string Text) : IEvent;

public sealed record TitleFieldFocused : IEvent;

public sealed record TitleWritten(WriterId Writer, ItemId Item, string Text) : IEvent;

/// The writer has stored what was written; until then the draft stays.
public sealed record TitleKept(WriterId Writer) : IEvent;

public sealed record WorkFinished(MessageId Work, int Count) : IEvent;
