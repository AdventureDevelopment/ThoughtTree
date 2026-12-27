using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed record ItemSelected(PaneName Pane, ItemId Item) : UserEvent;
