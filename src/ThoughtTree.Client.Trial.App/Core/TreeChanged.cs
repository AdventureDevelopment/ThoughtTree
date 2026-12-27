using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed record TreeChanged(IReadOnlyList<TreeEvent> Events, Tree Tree, ChangeOrigin Origin) : AppEvent;
