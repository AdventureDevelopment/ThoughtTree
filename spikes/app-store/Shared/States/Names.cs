namespace AppStore.Shared.States;

public enum PaneId
{
    Left,
    Right,
}

/// A name a feature gives its sheet. The interaction passes it on and never reads it.
public readonly record struct SheetId(string Value);

/// A name for what a message says; its words are the page's business.
public readonly record struct MessageId(string Value);
