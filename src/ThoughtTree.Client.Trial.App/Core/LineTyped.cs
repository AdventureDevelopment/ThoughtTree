namespace ThoughtTree.Client.Trial.App.Core;

public sealed record LineTyped(LineName Line, DraftText Text) : UserEvent;
