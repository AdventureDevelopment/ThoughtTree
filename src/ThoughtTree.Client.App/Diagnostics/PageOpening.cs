namespace ThoughtTree.Client.App.Diagnostics;

public sealed record PageOpening(TimeSpan OpenedAgo, TimeSpan? FirstAnswer, FetchedFiles? Files);
