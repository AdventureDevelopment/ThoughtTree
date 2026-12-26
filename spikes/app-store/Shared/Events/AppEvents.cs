using AppStore.Shared.Persist;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Events;

public interface IEvent;

public enum Origin
{
    ThisDevice,
    OtherDevice,
}

/// What the app store hears of the tree store: the events, whose they are, and the tree they led to.
public sealed record TreeEventsArrived(IReadOnlyList<TreeEvent> Events, Origin Origin, Tree.Tree Tree) : IEvent;

public sealed record Rehydrated(SavedStates Saved, Tree.Tree Tree) : IEvent;

public sealed record ListenerFailed(string Reason) : IEvent;

public sealed record ItemTicked(PaneId Pane, ItemId Item) : IEvent;

public sealed record ItemFocused(PaneId Pane, ItemId Item) : IEvent;

public sealed record SheetReady(SheetId Sheet) : IEvent;

public sealed record SheetClosed(SheetId Sheet) : IEvent;

/// Something was done that the tree events alone do not name; the message passes the name on unread.
public sealed record MessageWanted(MessageId Message, int Count) : IEvent;

public sealed record TitleTapped(PaneId Pane, ItemId Item) : IEvent;

public sealed record WritingConfirmed : IEvent;

public sealed record WritingBegan(PaneId Pane, ItemId Item, string Title) : IEvent;

public sealed record DraftTyped(string Text) : IEvent;

public sealed record WritingEnded : IEvent;
