using Contributions.Domain;

namespace Contributions.App.General;

public enum Keyboard
{
    Elsewhere,
    OnRow,
    InField,
}

/// Where the user is in a pane. The outline needs it for the one row that offers a place, and for the keyboard.
public sealed record Presence(ItemId? Current, ItemId? Written, Keyboard Keyboard)
{
    public static readonly Presence Nowhere = new(null, null, Keyboard.Elsewhere);
}

/// No contribution of the picture says this; at most one part does.
public interface IPresence
{
    Presence In(PaneId pane);
}
