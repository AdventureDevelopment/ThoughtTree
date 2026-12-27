using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed record TitleChosen(PaneName Pane, ItemId Item) : UserEvent;
