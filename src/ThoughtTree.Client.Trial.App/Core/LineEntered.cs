namespace ThoughtTree.Client.Trial.App.Core;

public sealed record LineEntered(LineName Line, DraftText Text) : UserEvent;
