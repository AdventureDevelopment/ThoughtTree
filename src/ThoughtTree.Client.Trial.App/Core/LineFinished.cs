using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed record LineFinished(PaneName Pane, ItemId Item) : AppEvent;
